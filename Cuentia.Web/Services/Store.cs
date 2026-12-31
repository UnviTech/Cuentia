using Cuentia.Shared.DTOs.Account;
using Cuentia.Shared.DTOs.Category;
using Cuentia.Shared.DTOs.Currency;
using Cuentia.Shared.DTOs.ExpensesGroup;
using Cuentia.Shared.DTOs.PaymentMethod;
using Cuentia.Shared.DTOs.PlannedExpense;
using Cuentia.Shared.DTOs.User;
using Cuentia.Shared.Enums;

namespace Cuentia.Web.Services;

/// <summary>
/// Datos que comparten todas las pantallas: catálogos, cuentas, grupos y gastos previstos.
/// </summary>
public class Store(ApiClient api, Session session)
{
    public List<CategoryReadDto> Categories { get; private set; } = [];
    public List<PaymentMethodReadDto> PaymentMethods { get; private set; } = [];
    public List<CurrencyReadDto> Currencies { get; private set; } = [];
    public List<AccountReadDto> Accounts { get; private set; } = [];
    public List<ExpensesGroupReadDto> Groups { get; private set; } = [];

    /// <summary>
    /// Los propios y los de tus grupos, primero el que antes vence. Los piden las pantallas que los muestran.
    /// </summary>
    public List<PlannedExpenseReadDto> Planned { get; private set; } = [];

    /// <summary>
    /// Grupos a los que te han invitado y no has respondido.
    /// </summary>
    public List<GroupInvitationReadDto> Invitations { get; private set; } = [];

    public async Task Load()
    {
        var user = api.Get<UserWithRoleReadDto>("users/current");
        var currencies = api.Get<List<CurrencyReadDto>>("currencies");
        await Task.WhenAll(user, currencies, LoadCategories(), LoadPaymentMethods(), LoadAccounts(), LoadGroups());

        session.User = await user;
        Currencies = await currencies;
    }

    public async Task LoadCategories() => Categories = await api.Get<List<CategoryReadDto>>("categories");

    public async Task LoadPaymentMethods() => PaymentMethods = await api.Get<List<PaymentMethodReadDto>>("payment-methods");

    public async Task LoadAccounts() => Accounts = await api.Get<List<AccountReadDto>>("accounts");

    /// <summary>
    /// También las invitaciones: aceptar una cambia las dos listas.
    /// </summary>
    public async Task LoadGroups()
    {
        var groups = api.Get<List<ExpensesGroupReadDto>>("expenses-groups");
        var invitations = api.Get<List<GroupInvitationReadDto>>("expenses-groups/invitations");
        await Task.WhenAll(groups, invitations);
        Groups = await groups;
        Invitations = await invitations;
    }


    public async Task LoadPlanned() => Planned = await api.Get<List<PlannedExpenseReadDto>>("planned-expenses");

    public CurrencyReadDto? CurrencyOf(int id) => Currencies.Find(x => x.ID == id);

    public string CategoryName(int id) => Labels.Category(Categories.Find(x => x.ID == id)?.Name);

    public IEnumerable<GroupMemberReadDto> ActiveMembers(int groupID)
        => Groups.Find(x => x.ID == groupID)?.Members.Where(x => x.Status == GroupMemberStatus.Active) ?? [];

    public string? MemberName(int? groupID, int userID) => Groups.Find(x => x.ID == groupID)?.Members.Find(x => x.UserID == userID)?.UserName;

    public string? GroupName(int? id) => Groups.Find(x => x.ID == id)?.Name;

    public string Money(decimal amount, int currencyID, bool sign = false)
        => Labels.Money(amount, CurrencyOf(currencyID)?.Symbol ?? "", sign);
}
