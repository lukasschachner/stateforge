using System.ComponentModel;
using Microsoft.AspNetCore.Routing;

namespace StateForge.AspNetCore.Routing;

internal static class StateMachineRouteValueBinder
{
    public static bool TryBind<TEntityId>(RouteValueDictionary values, string name, out TEntityId id)
    {
        if (!values.TryGetValue(name, out var raw))
        {
            var match = values.FirstOrDefault(kvp => kvp.Key.EndsWith("Id", StringComparison.OrdinalIgnoreCase) || string.Equals(kvp.Key, "id", StringComparison.OrdinalIgnoreCase));
            raw = match.Value;
        }
        if (raw is TEntityId typed) { id = typed; return true; }
        var text = Convert.ToString(raw, System.Globalization.CultureInfo.InvariantCulture);
        if (!string.IsNullOrWhiteSpace(text))
        {
            try
            {
                var converter = TypeDescriptor.GetConverter(typeof(TEntityId));
                if (converter.CanConvertFrom(typeof(string))) { id = (TEntityId)converter.ConvertFromInvariantString(text)!; return true; }
            }
            catch { }
        }
        id = default!; return false;
    }
}
