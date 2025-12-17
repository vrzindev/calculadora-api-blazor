namespace Calculadora.Services
{
    public class ToastService
    {
        public event Func<ToastMessage, Task>? OnShow;

        public Task ShowInfo(string message) => Show(message, "info");
        public Task ShowSuccess(string message) => Show(message, "success");
        public Task ShowError(string message) => Show(message, "danger");

        public async Task Show(string message, string level = "info")
        {
            if (OnShow != null)
            {
                await OnShow.Invoke(new ToastMessage { Message = message, Level = level });
            }
        }
    }

    public class ToastMessage
    {
        public string Message { get; set; } = string.Empty;
        public string Level { get; set; } = "info";
    }
}
