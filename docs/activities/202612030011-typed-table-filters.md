# Applied filters in server table requests

1. Completed — Validate the existing consumer and inspect the provisioning pilot.
2. Completed — Add the optional typed source and test paging, request replacement and compatibility.
3. Completed — Migrate the provisioning request table and verify the consumer suite.
4. Completed — Delivered the stable library package and the provisioning pilot to their main branches.

The regression starts on page three with an outstanding request, applies
Delivered=true and checks one page-zero request and one bound index reset.
The next page keeps the filter. A late response from the canceled request
cannot replace the new results. All 1,521 library tests passed. The consumer
suite passed before and after migration (2,760 passed and 23 skipped).

## Release and consumer verification

The [stable SUI package](https://www.nuget.org/packages/Sufficit.Blazor.UI/2.26.1203.246)
was published from ea1a063 after all main checks passed. The [tag workflow](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/47022357390)
published both the package and symbols. After the public nuspec returned HTTP 200
and the NuGet registration listed the version, the exact downloaded package passed
consumer restore, build and HTTP smoke checks at root and subpath. Release finalization
used the six tagged axe results to generate the [accessibility report](../../samples/Sufficit.Blazor.UI.Showcase/wwwroot/accessibility/2.26.1203.246.html)
and advance the binary compatibility baseline. A forced uncached restore and
local Release pack against that baseline passed.

The pilot implementation is [6bb3b6b6](https://github.com/sufficit/sufficit-blazor/commit/6bb3b6b6).
Packing against a sibling checkout had produced a timestamped requirement for an
unpublished SUI version. The [packing change](https://github.com/sufficit/sufficit-blazor/commit/755c5587)
uses the listed package when building the consumer for distribution. The verified
Packing restore resolved Sufficit.Blazor.UI/2.26.1203.246 as a package and the
generated nuspec declared that minimum. Both commits reached the consumer's main
branch, triggering [NuGet publication](https://github.com/sufficit/sufficit-blazor/actions/runs/47025669720)
and the [server deployment](https://github.com/sufficit/sufficit-blazor/actions/runs/47025669702).
