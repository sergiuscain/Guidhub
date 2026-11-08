namespace Guidhub.Modules.Accounts.Application.Authentication;

public interface ITelegramAuthService
{
    /// <summary>
    /// Проверяет подпись Telegram Login Widget.
    /// Возвращает true, если hash валиден и auth_date не старше допустимого.
    /// </summary>
    bool Validate(TelegramAuthData data);
}
