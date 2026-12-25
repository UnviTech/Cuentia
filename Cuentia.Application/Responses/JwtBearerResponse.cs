namespace Cuentia.Application.Responses;

public record JWTBearerResponse(string Token, DateTime ExpirationTime);
