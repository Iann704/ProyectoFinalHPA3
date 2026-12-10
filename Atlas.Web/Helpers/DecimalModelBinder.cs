using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Atlas.Web.Helpers;

// El input type=number envía el punto. es-CO lee ese punto como separador de miles.
public static class DecimalEntrada
{
    public static bool Intentar(string? texto, out decimal valor)
    {
        valor = 0;
        if (string.IsNullOrWhiteSpace(texto)) return false;

        var cultura = texto.Contains('.') && !texto.Contains(',')
            ? CultureInfo.InvariantCulture
            : CultureInfo.CurrentCulture;
        return decimal.TryParse(texto, NumberStyles.Number, cultura, out valor);
    }
}

public sealed class DecimalModelBinderProvider : IModelBinderProvider
{
    public IModelBinder? GetBinder(ModelBinderProviderContext context)
    {
        var tipo = context.Metadata.ModelType;
        if (tipo != typeof(decimal) && tipo != typeof(decimal?)) return null;
        return new Binder();
    }

    private sealed class Binder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            var raw = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
            if (raw == ValueProviderResult.None)
                return Task.CompletedTask;

            var texto = raw.FirstValue;
            if (string.IsNullOrWhiteSpace(texto))
            {
                if (bindingContext.ModelType == typeof(decimal?))
                    bindingContext.Result = ModelBindingResult.Success(null);
                return Task.CompletedTask;
            }

            if (DecimalEntrada.Intentar(texto, out var valor))
                bindingContext.Result = ModelBindingResult.Success(valor);
            else
                bindingContext.ModelState.TryAddModelError(bindingContext.ModelName, "Número no válido.");

            return Task.CompletedTask;
        }
    }
}
