using FacadePattern.Abstraction.Service;

namespace FacadePattern.Abstraction.Decoder
{
    public interface IOrderValidationDecorator
    {
        public bool CreateOrder(List<Product> products);
    }
}
