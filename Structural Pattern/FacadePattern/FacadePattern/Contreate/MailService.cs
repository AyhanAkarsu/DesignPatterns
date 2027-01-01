using FacadePattern.Abstraction.Service;

namespace FacadePattern.Contreate
{
    public class MailService : IMailService
    {
        public void SendMail()
        {
            Console.WriteLine("You order has been received");
        }
    }
}
