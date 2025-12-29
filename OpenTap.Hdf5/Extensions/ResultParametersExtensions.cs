using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;

namespace OpenTap.Hdf5.Extensions;

public static class ResultParametersExtensions
{
    public static Dictionary<string, string> ToStrDictionary(this ResultParameters parameters)
    {
        return parameters.ToDictionary(p => p.Group + "." + p.Name, p => p.Value.ToString(CultureInfo.InvariantCulture));
    }
    public static Dictionary<string, string> ToStrDictionary(this IParameters parameters)
    {
        return parameters.ToDictionary(p => p.Group + "." + p.Name, p => p.Value.ToString(CultureInfo.InvariantCulture));
    }
}