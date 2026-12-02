using Deque.AxeCore.Commons;
using Deque.AxeCore.Playwright;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using System.Globalization;
using System.Text.Json;

namespace Sufficit.Blazor.UI.BrowserTests;

/// <summary>Layout geometry of the catalog: headers, timeline, form rows and choice cards.</summary>
public sealed partial class CatalogBrowserTests
{
    [Test]
    public async Task PageHeader_WideCommandsWrapWithoutCrushingTheDescription()
    {
        foreach (var width in new[] { 800, 390 })
        {
            await Page.SetViewportSizeAsync(width, 1000);
            var dimensions = await Page.Locator(".sui-page-header").First.EvaluateAsync<double[]>(
                """
                header => {
                    // Reproduce a customer chip and commands occupying 600px.
                    header.style.width = '640px';
                    header.style.maxWidth = '100%';
                    const actions = header.querySelector('.sui-page-header__actions');
                    actions.style.width = '600px';
                    const identity = header.querySelector('.sui-page-header__identity').getBoundingClientRect();
                    const copy = header.querySelector('.sui-page-header__copy').getBoundingClientRect();
                    const commands = actions.getBoundingClientRect();
                    return [copy.width, copy.height, commands.top - identity.bottom,
                        commands.right - header.getBoundingClientRect().right];
                }
                """);
            Assert.That(dimensions[0], Is.GreaterThan(220), "Description was compressed by commands.");
            Assert.That(dimensions[1], Is.LessThan(160), "Identity gained an unintended fixed height.");
            Assert.That(dimensions[2], Is.GreaterThanOrEqualTo(0), "Commands did not move below identity.");
            Assert.That(dimensions[3], Is.LessThanOrEqualTo(1), "Commands overflowed the header.");
        }
    }

    [Test]
    public async Task TimelineMarkers_AreVerticallyCentredOnTheirText()
    {
        // The marker used to be positioned with a fixed `top: 2px`, tuned by eye
        // against one font size, so it sat about 4-5px below the optical centre
        // of its label — visible in the committed catalog baselines. Assert the
        // relationship instead of the offset, so this holds at any font or
        // marker size.
        var offsets = await Page.EvaluateAsync<double[]>(
            """
            () => Array.from(document.querySelectorAll('.sui-timeline__item')).map(item => {
                const marker = item.querySelector('.sui-timeline__marker');
                const body = item.querySelector('.sui-timeline__body');
                if (!marker || !body) return 0;

                const markerBox = marker.getBoundingClientRect();

                // Measure the first line box of the label, not the whole body:
                // a multi-line item would otherwise report a centre far below
                // the line the marker is meant to align with.
                const range = document.createRange();
                range.selectNodeContents(body);
                const firstLine = range.getClientRects()[0] ?? body.getBoundingClientRect();

                const markerCentre = markerBox.top + markerBox.height / 2;
                const lineCentre = firstLine.top + firstLine.height / 2;
                return markerCentre - lineCentre;
            })
            """);

        Assert.That(offsets, Is.Not.Empty, "Catalog rendered no timeline items to check.");
        foreach (var offset in offsets)
        {
            // One pixel of slack for sub-pixel layout and font rounding.
            Assert.That(Math.Abs(offset), Is.LessThanOrEqualTo(1.0),
                $"Timeline marker is {offset:0.##}px off the centre of its first line of text.");
        }
    }

    [Test]
    public async Task HorizontalFormFields_KeepLabelsAndControlsAligned()
    {
        await Page.AddScriptTagAsync(new PageAddScriptTagOptions
        {
            Path = Path.Combine(AppContext.BaseDirectory, "audit-field-alignment.js"),
        });

        var scenarios = new[]
        {
            (Width: 1280, Language: "pt-BR", Label: "Campo indisponível", WithError: false),
            (Width: 705, Language: "en-US", Label: "International retention and operational availability policy", WithError: true),
        };

        foreach (var scenario in scenarios)
        {
            await Page.SetViewportSizeAsync(scenario.Width, 1000);
            await Page.EvaluateAsync<object?>(
                """
                args => {
                    document.documentElement.lang = args.language;
                    const field = document.querySelector('.catalog__form-grid > .sui-field:nth-child(2)');
                    field.querySelector('.sui-field__label').textContent = args.label;
                    field.querySelector('[data-alignment-error]')?.remove();
                    if (args.withError) {
                        const error = document.createElement('span');
                        error.className = 'sui-field__error';
                        error.dataset.alignmentError = '';
                        error.textContent = 'The translated value is invalid.';
                        field.append(error);
                    }
                }
                """,
                new
                {
                    language = scenario.Language,
                    label = scenario.Label,
                    withError = scenario.WithError,
                });

            var reportJson = await Page.EvaluateAsync<string>(
                "() => JSON.stringify(SUIAlignmentAudit({ requireLabels: true }))");
            using var report = JsonDocument.Parse(reportJson);
            var root = report.RootElement;
            var comparisons = root.GetProperty("comparisons").GetInt32();
            var pairs = root.GetProperty("pairs");

            Assert.That(root.GetProperty("pass").GetBoolean(), Is.True,
                $"viewport {scenario.Width}px ({scenario.Language}): {reportJson}");
            Assert.That(root.GetProperty("measuredFields").GetInt32(), Is.EqualTo(5));
            Assert.That(comparisons, Is.GreaterThanOrEqualTo(2));
            Assert.That(pairs.GetArrayLength(), Is.EqualTo(comparisons));
            Assert.That(pairs.EnumerateArray().All(pair =>
                pair.GetProperty("left").GetString()?.StartsWith('#') is true
                && pair.GetProperty("right").GetString()?.StartsWith('#') is true), Is.True);
            Assert.That(root.GetProperty("diagnostics").GetArrayLength(), Is.Zero);
        }

        await Page.Locator(".catalog__form-grid > .sui-field:nth-child(2) .sui-field__input")
            .EvaluateAsync("control => control.style.transform = 'translateY(8px)'");
        var rejectedReportJson = await Page.EvaluateAsync<string>(
            "() => JSON.stringify(SUIAlignmentAudit({ requireLabels: true }))");
        using var rejectedReport = JsonDocument.Parse(rejectedReportJson);
        var rejectedRoot = rejectedReport.RootElement;
        var rejectedFailures = rejectedRoot.GetProperty("failures").EnumerateArray();

        Assert.That(rejectedRoot.GetProperty("pass").GetBoolean(), Is.False,
            "The auditor accepted a visibly displaced control.");
        Assert.That(rejectedFailures.Any(failure =>
            failure.GetProperty("reason").GetString() == "misaligned"
            && failure.GetProperty("dimension").GetString() == "control"), Is.True);
    }

    [Test]
    public async Task ChoiceCardsAndHeaders_KeepAConsistentVerticalRhythm()
    {
        foreach (var width in new[] { 1440, 390 })
        {
            await Page.SetViewportSizeAsync(width, 1000);
            await Page.GotoAsync(BaseUrl, new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
            await Expect(Page.Locator("[data-catalog-ready]")).ToBeVisibleAsync();

            var reportJson = await Page.EvaluateAsync<string>(
                """
                () => {
                    const box = element => element.getBoundingClientRect();
                    const centerY = rectangle => rectangle.top + rectangle.height / 2;
                    const cards = [...document.querySelectorAll('.sui-choice-card')].map(card => {
                        const cardBox = box(card);
                        const content = card.querySelector('.sui-choice-card__content');
                        const title = card.querySelector('.sui-choice-card__title');
                        const description = card.querySelector('.sui-choice-card__description');
                        const indicator = card.querySelector('.sui-choice-card__indicator');
                        const leading = card.querySelector('.sui-choice-card__leading');
                        return {
                            contentRatio: box(content).width / cardBox.width,
                            titleOverflow: title.scrollWidth - title.clientWidth,
                            descriptionOverflow: description
                                ? description.scrollWidth - description.clientWidth
                                : 0,
                            alignmentDeltas: [
                                Math.abs(centerY(box(content)) - centerY(cardBox)),
                                Math.abs(centerY(box(indicator)) - centerY(cardBox)),
                                leading ? Math.abs(centerY(box(leading)) - centerY(cardBox)) : 0,
                            ],
                        };
                    });

                    const pageHeader = box(document.querySelector('.sui-page-header'));
                    const pageTitle = document.querySelector('.sui-page-header__title');
                    const jump = box(document.querySelector('.catalog__jump'));
                    const badgeRow = box(document.querySelector('#data > .sui-stack'));
                    const typeGroup = document.querySelector('.catalog__type-sample');
                    const typeNodes = [...typeGroup.children].map(box);
                    const sectionGap = selector => {
                        const heading = document.querySelector(`${selector} > h2`);
                        return box(heading.nextElementSibling).top - box(heading).bottom;
                    };
                    const description = document.querySelector('#actions > .catalog__description');
                    const actionRow = document.querySelector('#actions > .sui-stack');

                    return JSON.stringify({
                        cards,
                        pageHeaderGap: jump.top - pageHeader.bottom,
                        pageTitleOutline: getComputedStyle(pageTitle).outlineStyle,
                        typeGroupGap: box(typeGroup).top - badgeRow.bottom,
                        typeInnerGaps: [
                            typeNodes[1].top - typeNodes[0].bottom,
                            typeNodes[2].top - typeNodes[1].bottom,
                        ],
                        directSectionGaps: ['#forms', '#navigation', '#data', '#feedback', '#layout']
                            .map(sectionGap),
                        stressGap: sectionGap('.catalog__stress'),
                        actionDescriptionGap:
                            box(description).top - box(document.querySelector('#actions > h2')).bottom,
                        actionContentGap: box(actionRow).top - box(description).bottom,
                    });
                }
                """);
            using var report = JsonDocument.Parse(reportJson);
            var root = report.RootElement;

            foreach (var card in root.GetProperty("cards").EnumerateArray())
            {
                Assert.That(card.GetProperty("contentRatio").GetDouble(), Is.GreaterThan(0.78),
                    $"choice content remained squeezed at {width}px: {reportJson}");
                Assert.That(card.GetProperty("titleOverflow").GetDouble(), Is.LessThanOrEqualTo(1));
                Assert.That(card.GetProperty("descriptionOverflow").GetDouble(), Is.LessThanOrEqualTo(1));
                Assert.That(card.GetProperty("alignmentDeltas").EnumerateArray().Select(value => value.GetDouble()), Is.All.LessThanOrEqualTo(1.1),
                    $"choice elements are vertically displaced at {width}px: {reportJson}");
            }

            Assert.That(root.GetProperty("pageHeaderGap").GetDouble(), Is.InRange(23, 25));
            Assert.That(root.GetProperty("pageTitleOutline").GetString(), Is.EqualTo("none"));
            Assert.That(root.GetProperty("typeGroupGap").GetDouble(), Is.InRange(23, 25));
            Assert.That(root.GetProperty("typeInnerGaps").EnumerateArray()
                .Select(value => value.GetDouble()), Is.All.InRange(3, 5));
            Assert.That(root.GetProperty("directSectionGaps").EnumerateArray()
                .Select(value => value.GetDouble()), Is.All.InRange(23, 25));
            Assert.That(root.GetProperty("stressGap").GetDouble(), Is.InRange(23, 25));
            Assert.That(root.GetProperty("actionDescriptionGap").GetDouble(), Is.InRange(7, 9));
            Assert.That(root.GetProperty("actionContentGap").GetDouble(), Is.InRange(23, 25));
        }
    }
}
