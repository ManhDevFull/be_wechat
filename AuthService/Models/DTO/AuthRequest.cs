public record RegisterRequest(string Name, string Phone, string Password);

public record LoginRequest(string Phone, string Password);
