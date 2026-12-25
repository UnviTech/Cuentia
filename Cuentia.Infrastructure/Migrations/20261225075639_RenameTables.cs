using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cuentia.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenameTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_asp_accounts_AspNetUsers_UserID",
                table: "asp_accounts");

            migrationBuilder.DropForeignKey(
                name: "FK_asp_Expenses_AspNetUsers_UserID",
                table: "asp_Expenses");

            migrationBuilder.DropForeignKey(
                name: "FK_asp_Expenses_asp_Categories_CategoryID",
                table: "asp_Expenses");

            migrationBuilder.DropForeignKey(
                name: "FK_asp_Expenses_asp_Currencies_CurrencyID",
                table: "asp_Expenses");

            migrationBuilder.DropForeignKey(
                name: "FK_asp_Expenses_asp_ExpensesGroups_ExpensesGroupID",
                table: "asp_Expenses");

            migrationBuilder.DropForeignKey(
                name: "FK_asp_Expenses_asp_PaymentMethods_PaymentMethodID",
                table: "asp_Expenses");

            migrationBuilder.DropForeignKey(
                name: "FK_asp_Expenses_asp_accounts_AccountID",
                table: "asp_Expenses");

            migrationBuilder.DropForeignKey(
                name: "FK_asp_ExpensesGroups_AspNetUsers_GuestID",
                table: "asp_ExpensesGroups");

            migrationBuilder.DropForeignKey(
                name: "FK_asp_ExpensesGroups_AspNetUsers_OwnerID",
                table: "asp_ExpensesGroups");

            migrationBuilder.DropForeignKey(
                name: "FK_asp_ExpensesGroups_asp_Categories_CategoryID",
                table: "asp_ExpensesGroups");

            migrationBuilder.DropForeignKey(
                name: "FK_asp_LanguageResources_asp_Languages_LanguageID",
                table: "asp_LanguageResources");

            migrationBuilder.DropForeignKey(
                name: "FK_asp_Transfers_AspNetUsers_UserID",
                table: "asp_Transfers");

            migrationBuilder.DropForeignKey(
                name: "FK_asp_Transfers_asp_Categories_CategoryID",
                table: "asp_Transfers");

            migrationBuilder.DropForeignKey(
                name: "FK_asp_Transfers_asp_Currencies_CurrencyID",
                table: "asp_Transfers");

            migrationBuilder.DropForeignKey(
                name: "FK_asp_Transfers_asp_ExpensesGroups_ExpensesGroupID",
                table: "asp_Transfers");

            migrationBuilder.DropForeignKey(
                name: "FK_asp_Transfers_asp_PaymentMethods_PaymentMethodID",
                table: "asp_Transfers");

            migrationBuilder.DropForeignKey(
                name: "FK_asp_Transfers_asp_accounts_AccountID",
                table: "asp_Transfers");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                table: "AspNetRoleClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                table: "AspNetUserClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                table: "AspNetUserLogins");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                table: "AspNetUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                table: "AspNetUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_asp_Languages_LanguageID",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                table: "AspNetUserTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserTokens",
                table: "AspNetUserTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUsers",
                table: "AspNetUsers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserRoles",
                table: "AspNetUserRoles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserLogins",
                table: "AspNetUserLogins");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserClaims",
                table: "AspNetUserClaims");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetRoles",
                table: "AspNetRoles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetRoleClaims",
                table: "AspNetRoleClaims");

            migrationBuilder.DropPrimaryKey(
                name: "PK_asp_Transfers",
                table: "asp_Transfers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_asp_PaymentMethods",
                table: "asp_PaymentMethods");

            migrationBuilder.DropPrimaryKey(
                name: "PK_asp_Languages",
                table: "asp_Languages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_asp_LanguageResources",
                table: "asp_LanguageResources");

            migrationBuilder.DropPrimaryKey(
                name: "PK_asp_ExpensesGroups",
                table: "asp_ExpensesGroups");

            migrationBuilder.DropPrimaryKey(
                name: "PK_asp_Expenses",
                table: "asp_Expenses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_asp_Currencies",
                table: "asp_Currencies");

            migrationBuilder.DropPrimaryKey(
                name: "PK_asp_Categories",
                table: "asp_Categories");

            migrationBuilder.DropPrimaryKey(
                name: "PK_asp_accounts",
                table: "asp_accounts");

            migrationBuilder.RenameTable(
                name: "AspNetUserTokens",
                newName: "UserTokens");

            migrationBuilder.RenameTable(
                name: "AspNetUsers",
                newName: "Users");

            migrationBuilder.RenameTable(
                name: "AspNetUserRoles",
                newName: "UserRoles");

            migrationBuilder.RenameTable(
                name: "AspNetUserLogins",
                newName: "UserLogins");

            migrationBuilder.RenameTable(
                name: "AspNetUserClaims",
                newName: "UserClaims");

            migrationBuilder.RenameTable(
                name: "AspNetRoles",
                newName: "Roles");

            migrationBuilder.RenameTable(
                name: "AspNetRoleClaims",
                newName: "RoleClaims");

            migrationBuilder.RenameTable(
                name: "asp_Transfers",
                newName: "Transfers");

            migrationBuilder.RenameTable(
                name: "asp_PaymentMethods",
                newName: "PaymentMethods");

            migrationBuilder.RenameTable(
                name: "asp_Languages",
                newName: "Languages");

            migrationBuilder.RenameTable(
                name: "asp_LanguageResources",
                newName: "LanguageResources");

            migrationBuilder.RenameTable(
                name: "asp_ExpensesGroups",
                newName: "ExpensesGroups");

            migrationBuilder.RenameTable(
                name: "asp_Expenses",
                newName: "Expenses");

            migrationBuilder.RenameTable(
                name: "asp_Currencies",
                newName: "Currencies");

            migrationBuilder.RenameTable(
                name: "asp_Categories",
                newName: "Categories");

            migrationBuilder.RenameTable(
                name: "asp_accounts",
                newName: "Accounts");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUsers_LanguageID",
                table: "Users",
                newName: "IX_Users_LanguageID");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "UserRoles",
                newName: "IX_UserRoles_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "UserLogins",
                newName: "IX_UserLogins_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "UserClaims",
                newName: "IX_UserClaims_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "RoleClaims",
                newName: "IX_RoleClaims_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_asp_Transfers_UserID",
                table: "Transfers",
                newName: "IX_Transfers_UserID");

            migrationBuilder.RenameIndex(
                name: "IX_asp_Transfers_PaymentMethodID",
                table: "Transfers",
                newName: "IX_Transfers_PaymentMethodID");

            migrationBuilder.RenameIndex(
                name: "IX_asp_Transfers_ExpensesGroupID",
                table: "Transfers",
                newName: "IX_Transfers_ExpensesGroupID");

            migrationBuilder.RenameIndex(
                name: "IX_asp_Transfers_CurrencyID",
                table: "Transfers",
                newName: "IX_Transfers_CurrencyID");

            migrationBuilder.RenameIndex(
                name: "IX_asp_Transfers_CategoryID",
                table: "Transfers",
                newName: "IX_Transfers_CategoryID");

            migrationBuilder.RenameIndex(
                name: "IX_asp_Transfers_AccountID",
                table: "Transfers",
                newName: "IX_Transfers_AccountID");

            migrationBuilder.RenameIndex(
                name: "IX_asp_PaymentMethods_MethodType_ProviderName",
                table: "PaymentMethods",
                newName: "IX_PaymentMethods_MethodType_ProviderName");

            migrationBuilder.RenameIndex(
                name: "IX_asp_Languages_Code",
                table: "Languages",
                newName: "IX_Languages_Code");

            migrationBuilder.RenameIndex(
                name: "IX_asp_LanguageResources_LanguageID",
                table: "LanguageResources",
                newName: "IX_LanguageResources_LanguageID");

            migrationBuilder.RenameIndex(
                name: "IX_asp_ExpensesGroups_OwnerID",
                table: "ExpensesGroups",
                newName: "IX_ExpensesGroups_OwnerID");

            migrationBuilder.RenameIndex(
                name: "IX_asp_ExpensesGroups_GuestID",
                table: "ExpensesGroups",
                newName: "IX_ExpensesGroups_GuestID");

            migrationBuilder.RenameIndex(
                name: "IX_asp_ExpensesGroups_CategoryID",
                table: "ExpensesGroups",
                newName: "IX_ExpensesGroups_CategoryID");

            migrationBuilder.RenameIndex(
                name: "IX_asp_Expenses_UserID",
                table: "Expenses",
                newName: "IX_Expenses_UserID");

            migrationBuilder.RenameIndex(
                name: "IX_asp_Expenses_PaymentMethodID",
                table: "Expenses",
                newName: "IX_Expenses_PaymentMethodID");

            migrationBuilder.RenameIndex(
                name: "IX_asp_Expenses_ExpensesGroupID",
                table: "Expenses",
                newName: "IX_Expenses_ExpensesGroupID");

            migrationBuilder.RenameIndex(
                name: "IX_asp_Expenses_CurrencyID",
                table: "Expenses",
                newName: "IX_Expenses_CurrencyID");

            migrationBuilder.RenameIndex(
                name: "IX_asp_Expenses_CategoryID",
                table: "Expenses",
                newName: "IX_Expenses_CategoryID");

            migrationBuilder.RenameIndex(
                name: "IX_asp_Expenses_AccountID",
                table: "Expenses",
                newName: "IX_Expenses_AccountID");

            migrationBuilder.RenameIndex(
                name: "IX_asp_Currencies_CodeISO",
                table: "Currencies",
                newName: "IX_Currencies_CodeISO");

            migrationBuilder.RenameIndex(
                name: "IX_asp_Categories_Name",
                table: "Categories",
                newName: "IX_Categories_Name");

            migrationBuilder.RenameIndex(
                name: "IX_asp_accounts_UserID",
                table: "Accounts",
                newName: "IX_Accounts_UserID");

            migrationBuilder.RenameIndex(
                name: "IX_asp_accounts_IBAN",
                table: "Accounts",
                newName: "IX_Accounts_IBAN");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserTokens",
                table: "UserTokens",
                columns: new[] { "UserId", "LoginProvider", "Name" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Users",
                table: "Users",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserRoles",
                table: "UserRoles",
                columns: new[] { "UserId", "RoleId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserLogins",
                table: "UserLogins",
                columns: new[] { "LoginProvider", "ProviderKey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserClaims",
                table: "UserClaims",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Roles",
                table: "Roles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RoleClaims",
                table: "RoleClaims",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Transfers",
                table: "Transfers",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PaymentMethods",
                table: "PaymentMethods",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Languages",
                table: "Languages",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LanguageResources",
                table: "LanguageResources",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ExpensesGroups",
                table: "ExpensesGroups",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Expenses",
                table: "Expenses",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Currencies",
                table: "Currencies",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Categories",
                table: "Categories",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Accounts",
                table: "Accounts",
                column: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Accounts_Users_UserID",
                table: "Accounts",
                column: "UserID",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Expenses_Accounts_AccountID",
                table: "Expenses",
                column: "AccountID",
                principalTable: "Accounts",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Expenses_Categories_CategoryID",
                table: "Expenses",
                column: "CategoryID",
                principalTable: "Categories",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Expenses_Currencies_CurrencyID",
                table: "Expenses",
                column: "CurrencyID",
                principalTable: "Currencies",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Expenses_ExpensesGroups_ExpensesGroupID",
                table: "Expenses",
                column: "ExpensesGroupID",
                principalTable: "ExpensesGroups",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Expenses_PaymentMethods_PaymentMethodID",
                table: "Expenses",
                column: "PaymentMethodID",
                principalTable: "PaymentMethods",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Expenses_Users_UserID",
                table: "Expenses",
                column: "UserID",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExpensesGroups_Categories_CategoryID",
                table: "ExpensesGroups",
                column: "CategoryID",
                principalTable: "Categories",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExpensesGroups_Users_GuestID",
                table: "ExpensesGroups",
                column: "GuestID",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExpensesGroups_Users_OwnerID",
                table: "ExpensesGroups",
                column: "OwnerID",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LanguageResources_Languages_LanguageID",
                table: "LanguageResources",
                column: "LanguageID",
                principalTable: "Languages",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RoleClaims_Roles_RoleId",
                table: "RoleClaims",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Transfers_Accounts_AccountID",
                table: "Transfers",
                column: "AccountID",
                principalTable: "Accounts",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Transfers_Categories_CategoryID",
                table: "Transfers",
                column: "CategoryID",
                principalTable: "Categories",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Transfers_Currencies_CurrencyID",
                table: "Transfers",
                column: "CurrencyID",
                principalTable: "Currencies",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Transfers_ExpensesGroups_ExpensesGroupID",
                table: "Transfers",
                column: "ExpensesGroupID",
                principalTable: "ExpensesGroups",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Transfers_PaymentMethods_PaymentMethodID",
                table: "Transfers",
                column: "PaymentMethodID",
                principalTable: "PaymentMethods",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Transfers_Users_UserID",
                table: "Transfers",
                column: "UserID",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UserClaims_Users_UserId",
                table: "UserClaims",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserLogins_Users_UserId",
                table: "UserLogins",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserRoles_Roles_RoleId",
                table: "UserRoles",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserRoles_Users_UserId",
                table: "UserRoles",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Languages_LanguageID",
                table: "Users",
                column: "LanguageID",
                principalTable: "Languages",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UserTokens_Users_UserId",
                table: "UserTokens",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Accounts_Users_UserID",
                table: "Accounts");

            migrationBuilder.DropForeignKey(
                name: "FK_Expenses_Accounts_AccountID",
                table: "Expenses");

            migrationBuilder.DropForeignKey(
                name: "FK_Expenses_Categories_CategoryID",
                table: "Expenses");

            migrationBuilder.DropForeignKey(
                name: "FK_Expenses_Currencies_CurrencyID",
                table: "Expenses");

            migrationBuilder.DropForeignKey(
                name: "FK_Expenses_ExpensesGroups_ExpensesGroupID",
                table: "Expenses");

            migrationBuilder.DropForeignKey(
                name: "FK_Expenses_PaymentMethods_PaymentMethodID",
                table: "Expenses");

            migrationBuilder.DropForeignKey(
                name: "FK_Expenses_Users_UserID",
                table: "Expenses");

            migrationBuilder.DropForeignKey(
                name: "FK_ExpensesGroups_Categories_CategoryID",
                table: "ExpensesGroups");

            migrationBuilder.DropForeignKey(
                name: "FK_ExpensesGroups_Users_GuestID",
                table: "ExpensesGroups");

            migrationBuilder.DropForeignKey(
                name: "FK_ExpensesGroups_Users_OwnerID",
                table: "ExpensesGroups");

            migrationBuilder.DropForeignKey(
                name: "FK_LanguageResources_Languages_LanguageID",
                table: "LanguageResources");

            migrationBuilder.DropForeignKey(
                name: "FK_RoleClaims_Roles_RoleId",
                table: "RoleClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_Transfers_Accounts_AccountID",
                table: "Transfers");

            migrationBuilder.DropForeignKey(
                name: "FK_Transfers_Categories_CategoryID",
                table: "Transfers");

            migrationBuilder.DropForeignKey(
                name: "FK_Transfers_Currencies_CurrencyID",
                table: "Transfers");

            migrationBuilder.DropForeignKey(
                name: "FK_Transfers_ExpensesGroups_ExpensesGroupID",
                table: "Transfers");

            migrationBuilder.DropForeignKey(
                name: "FK_Transfers_PaymentMethods_PaymentMethodID",
                table: "Transfers");

            migrationBuilder.DropForeignKey(
                name: "FK_Transfers_Users_UserID",
                table: "Transfers");

            migrationBuilder.DropForeignKey(
                name: "FK_UserClaims_Users_UserId",
                table: "UserClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_UserLogins_Users_UserId",
                table: "UserLogins");

            migrationBuilder.DropForeignKey(
                name: "FK_UserRoles_Roles_RoleId",
                table: "UserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_UserRoles_Users_UserId",
                table: "UserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Languages_LanguageID",
                table: "Users");

            migrationBuilder.DropForeignKey(
                name: "FK_UserTokens_Users_UserId",
                table: "UserTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserTokens",
                table: "UserTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Users",
                table: "Users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserRoles",
                table: "UserRoles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserLogins",
                table: "UserLogins");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserClaims",
                table: "UserClaims");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Transfers",
                table: "Transfers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Roles",
                table: "Roles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RoleClaims",
                table: "RoleClaims");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PaymentMethods",
                table: "PaymentMethods");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Languages",
                table: "Languages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LanguageResources",
                table: "LanguageResources");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ExpensesGroups",
                table: "ExpensesGroups");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Expenses",
                table: "Expenses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Currencies",
                table: "Currencies");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Categories",
                table: "Categories");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Accounts",
                table: "Accounts");

            migrationBuilder.RenameTable(
                name: "UserTokens",
                newName: "AspNetUserTokens");

            migrationBuilder.RenameTable(
                name: "Users",
                newName: "AspNetUsers");

            migrationBuilder.RenameTable(
                name: "UserRoles",
                newName: "AspNetUserRoles");

            migrationBuilder.RenameTable(
                name: "UserLogins",
                newName: "AspNetUserLogins");

            migrationBuilder.RenameTable(
                name: "UserClaims",
                newName: "AspNetUserClaims");

            migrationBuilder.RenameTable(
                name: "Transfers",
                newName: "asp_Transfers");

            migrationBuilder.RenameTable(
                name: "Roles",
                newName: "AspNetRoles");

            migrationBuilder.RenameTable(
                name: "RoleClaims",
                newName: "AspNetRoleClaims");

            migrationBuilder.RenameTable(
                name: "PaymentMethods",
                newName: "asp_PaymentMethods");

            migrationBuilder.RenameTable(
                name: "Languages",
                newName: "asp_Languages");

            migrationBuilder.RenameTable(
                name: "LanguageResources",
                newName: "asp_LanguageResources");

            migrationBuilder.RenameTable(
                name: "ExpensesGroups",
                newName: "asp_ExpensesGroups");

            migrationBuilder.RenameTable(
                name: "Expenses",
                newName: "asp_Expenses");

            migrationBuilder.RenameTable(
                name: "Currencies",
                newName: "asp_Currencies");

            migrationBuilder.RenameTable(
                name: "Categories",
                newName: "asp_Categories");

            migrationBuilder.RenameTable(
                name: "Accounts",
                newName: "asp_accounts");

            migrationBuilder.RenameIndex(
                name: "IX_Users_LanguageID",
                table: "AspNetUsers",
                newName: "IX_AspNetUsers_LanguageID");

            migrationBuilder.RenameIndex(
                name: "IX_UserRoles_RoleId",
                table: "AspNetUserRoles",
                newName: "IX_AspNetUserRoles_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_UserLogins_UserId",
                table: "AspNetUserLogins",
                newName: "IX_AspNetUserLogins_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_UserClaims_UserId",
                table: "AspNetUserClaims",
                newName: "IX_AspNetUserClaims_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Transfers_UserID",
                table: "asp_Transfers",
                newName: "IX_asp_Transfers_UserID");

            migrationBuilder.RenameIndex(
                name: "IX_Transfers_PaymentMethodID",
                table: "asp_Transfers",
                newName: "IX_asp_Transfers_PaymentMethodID");

            migrationBuilder.RenameIndex(
                name: "IX_Transfers_ExpensesGroupID",
                table: "asp_Transfers",
                newName: "IX_asp_Transfers_ExpensesGroupID");

            migrationBuilder.RenameIndex(
                name: "IX_Transfers_CurrencyID",
                table: "asp_Transfers",
                newName: "IX_asp_Transfers_CurrencyID");

            migrationBuilder.RenameIndex(
                name: "IX_Transfers_CategoryID",
                table: "asp_Transfers",
                newName: "IX_asp_Transfers_CategoryID");

            migrationBuilder.RenameIndex(
                name: "IX_Transfers_AccountID",
                table: "asp_Transfers",
                newName: "IX_asp_Transfers_AccountID");

            migrationBuilder.RenameIndex(
                name: "IX_RoleClaims_RoleId",
                table: "AspNetRoleClaims",
                newName: "IX_AspNetRoleClaims_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_PaymentMethods_MethodType_ProviderName",
                table: "asp_PaymentMethods",
                newName: "IX_asp_PaymentMethods_MethodType_ProviderName");

            migrationBuilder.RenameIndex(
                name: "IX_Languages_Code",
                table: "asp_Languages",
                newName: "IX_asp_Languages_Code");

            migrationBuilder.RenameIndex(
                name: "IX_LanguageResources_LanguageID",
                table: "asp_LanguageResources",
                newName: "IX_asp_LanguageResources_LanguageID");

            migrationBuilder.RenameIndex(
                name: "IX_ExpensesGroups_OwnerID",
                table: "asp_ExpensesGroups",
                newName: "IX_asp_ExpensesGroups_OwnerID");

            migrationBuilder.RenameIndex(
                name: "IX_ExpensesGroups_GuestID",
                table: "asp_ExpensesGroups",
                newName: "IX_asp_ExpensesGroups_GuestID");

            migrationBuilder.RenameIndex(
                name: "IX_ExpensesGroups_CategoryID",
                table: "asp_ExpensesGroups",
                newName: "IX_asp_ExpensesGroups_CategoryID");

            migrationBuilder.RenameIndex(
                name: "IX_Expenses_UserID",
                table: "asp_Expenses",
                newName: "IX_asp_Expenses_UserID");

            migrationBuilder.RenameIndex(
                name: "IX_Expenses_PaymentMethodID",
                table: "asp_Expenses",
                newName: "IX_asp_Expenses_PaymentMethodID");

            migrationBuilder.RenameIndex(
                name: "IX_Expenses_ExpensesGroupID",
                table: "asp_Expenses",
                newName: "IX_asp_Expenses_ExpensesGroupID");

            migrationBuilder.RenameIndex(
                name: "IX_Expenses_CurrencyID",
                table: "asp_Expenses",
                newName: "IX_asp_Expenses_CurrencyID");

            migrationBuilder.RenameIndex(
                name: "IX_Expenses_CategoryID",
                table: "asp_Expenses",
                newName: "IX_asp_Expenses_CategoryID");

            migrationBuilder.RenameIndex(
                name: "IX_Expenses_AccountID",
                table: "asp_Expenses",
                newName: "IX_asp_Expenses_AccountID");

            migrationBuilder.RenameIndex(
                name: "IX_Currencies_CodeISO",
                table: "asp_Currencies",
                newName: "IX_asp_Currencies_CodeISO");

            migrationBuilder.RenameIndex(
                name: "IX_Categories_Name",
                table: "asp_Categories",
                newName: "IX_asp_Categories_Name");

            migrationBuilder.RenameIndex(
                name: "IX_Accounts_UserID",
                table: "asp_accounts",
                newName: "IX_asp_accounts_UserID");

            migrationBuilder.RenameIndex(
                name: "IX_Accounts_IBAN",
                table: "asp_accounts",
                newName: "IX_asp_accounts_IBAN");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserTokens",
                table: "AspNetUserTokens",
                columns: new[] { "UserId", "LoginProvider", "Name" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUsers",
                table: "AspNetUsers",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserRoles",
                table: "AspNetUserRoles",
                columns: new[] { "UserId", "RoleId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserLogins",
                table: "AspNetUserLogins",
                columns: new[] { "LoginProvider", "ProviderKey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserClaims",
                table: "AspNetUserClaims",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_asp_Transfers",
                table: "asp_Transfers",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetRoles",
                table: "AspNetRoles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetRoleClaims",
                table: "AspNetRoleClaims",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_asp_PaymentMethods",
                table: "asp_PaymentMethods",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_asp_Languages",
                table: "asp_Languages",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_asp_LanguageResources",
                table: "asp_LanguageResources",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_asp_ExpensesGroups",
                table: "asp_ExpensesGroups",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_asp_Expenses",
                table: "asp_Expenses",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_asp_Currencies",
                table: "asp_Currencies",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_asp_Categories",
                table: "asp_Categories",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_asp_accounts",
                table: "asp_accounts",
                column: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_asp_accounts_AspNetUsers_UserID",
                table: "asp_accounts",
                column: "UserID",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_asp_Expenses_AspNetUsers_UserID",
                table: "asp_Expenses",
                column: "UserID",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_asp_Expenses_asp_Categories_CategoryID",
                table: "asp_Expenses",
                column: "CategoryID",
                principalTable: "asp_Categories",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_asp_Expenses_asp_Currencies_CurrencyID",
                table: "asp_Expenses",
                column: "CurrencyID",
                principalTable: "asp_Currencies",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_asp_Expenses_asp_ExpensesGroups_ExpensesGroupID",
                table: "asp_Expenses",
                column: "ExpensesGroupID",
                principalTable: "asp_ExpensesGroups",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_asp_Expenses_asp_PaymentMethods_PaymentMethodID",
                table: "asp_Expenses",
                column: "PaymentMethodID",
                principalTable: "asp_PaymentMethods",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_asp_Expenses_asp_accounts_AccountID",
                table: "asp_Expenses",
                column: "AccountID",
                principalTable: "asp_accounts",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_asp_ExpensesGroups_AspNetUsers_GuestID",
                table: "asp_ExpensesGroups",
                column: "GuestID",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_asp_ExpensesGroups_AspNetUsers_OwnerID",
                table: "asp_ExpensesGroups",
                column: "OwnerID",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_asp_ExpensesGroups_asp_Categories_CategoryID",
                table: "asp_ExpensesGroups",
                column: "CategoryID",
                principalTable: "asp_Categories",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_asp_LanguageResources_asp_Languages_LanguageID",
                table: "asp_LanguageResources",
                column: "LanguageID",
                principalTable: "asp_Languages",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_asp_Transfers_AspNetUsers_UserID",
                table: "asp_Transfers",
                column: "UserID",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_asp_Transfers_asp_Categories_CategoryID",
                table: "asp_Transfers",
                column: "CategoryID",
                principalTable: "asp_Categories",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_asp_Transfers_asp_Currencies_CurrencyID",
                table: "asp_Transfers",
                column: "CurrencyID",
                principalTable: "asp_Currencies",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_asp_Transfers_asp_ExpensesGroups_ExpensesGroupID",
                table: "asp_Transfers",
                column: "ExpensesGroupID",
                principalTable: "asp_ExpensesGroups",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_asp_Transfers_asp_PaymentMethods_PaymentMethodID",
                table: "asp_Transfers",
                column: "PaymentMethodID",
                principalTable: "asp_PaymentMethods",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_asp_Transfers_asp_accounts_AccountID",
                table: "asp_Transfers",
                column: "AccountID",
                principalTable: "asp_accounts",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                table: "AspNetUserClaims",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                table: "AspNetUserLogins",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                table: "AspNetUserRoles",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_asp_Languages_LanguageID",
                table: "AspNetUsers",
                column: "LanguageID",
                principalTable: "asp_Languages",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                table: "AspNetUserTokens",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
