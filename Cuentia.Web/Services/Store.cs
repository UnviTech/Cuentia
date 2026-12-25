using Cuentia.Shared.DTOs.Account;
using Cuentia.Shared.DTOs.Category;
using Cuentia.Shared.DTOs.Currency;
using Cuentia.Shared.DTOs.ExpensesGroup;
using Cuentia.Shared.DTOs.PaymentMethod;
using Cuentia.Shared.DTOs.User;

namespace Cuentia.Web.Services;

/// <summary>
/// Datos que comparten todas las pantallas: catálogos, cuentas y grupos.
/// </summary>
public class Store(ApiClient api, Session session)
{
    public List<CategoryReadDto> Categories { get; private set; } = [];
    public List<PaymentMethodReadDto> PaymentMethods { get; private set; } = [];
    public List<CurrencyReadDto> Currencies { get; private set; } = [];
    public List<AccountReadDto> Accounts { get; private set; } = [];
    public List<ExpensesGroupReadDto> Groups { get; private set; } = [];

    public async Task Load()
    {
        var user = api.Get<UserReadDto>("users/current");
        var categories = api.Get<List<CategoryReadDto>>("categories");
        var methods = api.Get<List<PaymentMethodReadDto>>("payment-methods");
        var currencies = api.Get<List<CurrencyReadDto>>("currencies");
        await Task.WhenAll(user, categories, methods, currencies, LoadAccounts(), LoadGroups());

        session.User = await user;
        Categories = await categories;
        PaymentMethods = await methods;
        Currencies = await currencies;
    }

    public async Task LoadAccounts() => Accounts = await api.Get<List<AccountReadDto>>("accounts");

    public async Task LoadGroups() => Groups = await api.Get<List<ExpensesGroupReadDto>>("expenses-groups");

    public CurrencyReadDto? CurrencyOf(int id) => Currencies.Find(x => x.ID == id);

    public string CategoryName(int id) => Labels.Category(Categories.Find(x => x.ID == id)?.Name);

    public string Money(decimal amount, int currencyID, bool sign = false)
        => Labels.Money(amount, CurrencyOf(currencyID)?.Symbol ?? "", sign);
}
