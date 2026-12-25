namespace Cuentia.Shared.Responses;

public record JWTBearerResponse(string Token, DateTime ExpirationTime);
