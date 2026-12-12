namespace Backend.Services.Interfaces
{
    public interface IWhatsappService
    {
        Task EnviarMensagemAsync(string telefone, string mensagem);
    }
}
