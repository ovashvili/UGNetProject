namespace OrdersApi.Dtos.Auth;

public record AuthResponse(string Token, string TokenType, DateTime ExpiresAt);
