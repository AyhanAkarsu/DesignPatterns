// Sepet, sipariş ve e-posta işlemlerini basit bir arayüzle birleştirir.
using FacadePattern.Abstraction.Service;
using FacadePattern.Contreate;
using FacadePattern.Facade;

Product product1 = new()
{
    Id = 1,
    Name = "try1",
    Description = "try product1"
};

Product product2 = new()
{
    Id = 2,
    Name = "try2",
    Description = "try product2"
};

Product product3 = new()
{
    Id = 3,
    Name = "try3",
    Description = "try product3"
};

ProductService productService = new ProductService();

productService.AddProduct(product1);
productService.AddProduct(product2);
productService.AddProduct(product3);

Console.WriteLine("****************************");

List<Product> products = productService.GetProducts();

BasketService basketService = new BasketService();

basketService.AddBasket(products);

OrderCompleteFacade orderCompleteFacade = new(basketService);

orderCompleteFacade.Complete();
