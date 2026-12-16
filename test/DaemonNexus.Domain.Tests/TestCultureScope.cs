using System;
using System.Globalization;

namespace DaemonNexus;

/// <summary>
/// Applies an explicit culture for the duration of a test so that month-name
/// formatting assertions do not depend on the developer machine's locale.
/// The previous culture is restored on dispose.
/// </summary>
internal sealed class TestCultureScope : IDisposable
{
    private readonly CultureInfo _previousCulture;
    private readonly CultureInfo _previousUiCulture;

    public TestCultureScope(string cultureName)
    {
        _previousCulture = CultureInfo.CurrentCulture;
        _previousUiCulture = CultureInfo.CurrentUICulture;

        var culture = CultureInfo.GetCultureInfo(cultureName);
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;
    }

    public void Dispose()
    {
        CultureInfo.CurrentCulture = _previousCulture;
        CultureInfo.CurrentUICulture = _previousUiCulture;
    }
}
