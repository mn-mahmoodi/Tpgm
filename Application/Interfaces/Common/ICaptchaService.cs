namespace Application.Interfaces.Common
{
    public interface ICaptchaService
    {
        (string captchaId, string imageBase64) GenerateCaptcha();
        bool ValidateCaptcha(string captchaId, string code);
    }
}
