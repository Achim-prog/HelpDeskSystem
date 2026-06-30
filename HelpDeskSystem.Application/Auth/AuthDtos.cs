namespace HelpDeskSystem.Application.Auth;

// запрос на вход (логин и пароль)
public record LoginRequest(string UserName, string Password);

// ответ при успешном входе (токен, имя, роль)
public record LoginResponse(string Token, string UserName, string Role);