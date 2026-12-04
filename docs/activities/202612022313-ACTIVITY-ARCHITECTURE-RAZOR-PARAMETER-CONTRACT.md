# Razor parameter compatibility

The [reviewed API baseline](../../eng/PublicApiBaseline.txt) includes 755 public
Blazor parameter declarations. Inherited parameters are recorded on their
declaring type. The entry for SUIComponentBase.AdditionalAttributes also
records CaptureUnmatchedValues.

Two isolated builds exercised the compatibility diagnostic. Removing Parameter
from SUIDataTable.PageIndex removed its parameter entry despite preserving its
CLR property. Disabling CaptureUnmatchedValues on AdditionalAttributes
reported the exact property and flag change. Both mutations failed the
existing CI compatibility test.

With the original library, all 1,518 unit and contract tests passed. Chromium,
Firefox and WebKit verified that clicking Next in the compiled Razor fixture
changed the bound parent index from zero to one and displayed the second page.
