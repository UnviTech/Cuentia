using Cuentia.Shared.DTOs.Category;
using Cuentia.Shared.DTOs.PaymentMethod;
using Cuentia.Shared.Resources;
using Cuentia.Web.Services;

using Microsoft.AspNetCore.Components;

namespace Cuentia.Web.Components;

/// <summary>
/// Categorías y métodos de pago, que solo gestionan los administradores.
/// </summary>
public partial class CatalogPanel
{
    [Inject] private ApiClient Api { get; set; } = null!;
    [Inject] private Store Store { get; set; } = null!;

    // sin efectivo: se muestra sin proveedor, y dos no se distinguirían
    private static readonly string[] MethodTypes = ["Card", "BankTransfer", "Other"];

    private string categoryName = "", methodName = "";
    private string methodType = MethodTypes[0];
    private bool busy;
    private string? categoryError, methodError;

    private static string TypeName(string type) => type switch
    {
        "Cash" => Texts.MethodTypeCash,
        "Card" => Texts.MethodTypeCard,
        "BankTransfer" => Texts.MethodTypeTransfer,
        "Other" => Texts.MethodTypeOther,
        _ => type
    };

    private async Task AddCategory()
    {
        var name = categoryName.Trim();
        // la API compara con el nombre guardado: no sabe que "Comida" es "Food" traducido
        if (Store.Categories.Exists(x => Labels.Category(x.Name).Equals(name, StringComparison.CurrentCultureIgnoreCase)))
        {
            categoryError = Texts.CategoryExists;
            return;
        }

        categoryError = await Try(async () =>
        {
            await Api.Post<CategoryReadDto>("categories", new CategoryCreateDto { Name = name });
            categoryName = "";
            await Store.LoadCategories();
        });
    }

    private async Task RemoveCategory(int id) => categoryError = await Try(async () =>
    {
        await Api.Delete($"categories/{id}");
        await Store.LoadCategories();
    });

    private async Task AddMethod() => methodError = await Try(async () =>
    {
        await Api.Post<PaymentMethodReadDto>("payment-methods", new PaymentMethodCreateDto { MethodType = methodType, ProviderName = methodName.Trim() });
        methodName = "";
        await Store.LoadPaymentMethods();
    });

    private async Task RemoveMethod(int id) => methodError = await Try(async () =>
    {
        await Api.Delete($"payment-methods/{id}");
        await Store.LoadPaymentMethods();
    });

    /// <summary>
    /// Devuelve el mensaje del error, o null si ha ido bien.
    /// </summary>
    private async Task<string?> Try(Func<Task> action)
    {
        busy = true;
        try
        {
            await action();
            return null;
        }
        catch (ApiException ex)
        {
            return ex.Message;
        }
        finally
        {
            busy = false;
        }
    }
}
