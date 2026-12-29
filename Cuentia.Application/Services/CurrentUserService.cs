using Cuentia.Application.Interfaces;
using Cuentia.Domain.Constants;
using Cuentia.Domain.Exceptions;
using Cuentia.Shared.Resources;

using Microsoft.AspNetCore.Http;

namespace Cuentia.Application.Services;

public class CurrentUserService : ICurrentUserService
{
    #region Fields & Dependencies
    private readonly IHttpContextAccessor _http;
    #endregion

    #region Constructors
    public CurrentUserService(IHttpContextAccessor http) => _http = http;
    #endregion

    #region Properties
    public int ID => int.TryParse(_http.HttpContext?.User.FindFirst("sub")?.Value, out var id)
        ? id
        : throw new ForbiddenException("The token does not identify a user. Log in again.", Texts.SessionInvalid);

    public bool IsAdmin => _http.HttpContext?.User.IsInRole(AppRoles.Admin) ?? false;
    #endregion
}
