// Ürün kaydetme işlevini doğrulama ve günlük kaydıyla genişletir.
using DecoratorPattern.Contreate;
using DecoratorPattern.Decorator;


var core = new ProductService();

var withValidation = new ValidationDecorator(core);

var withLogging  = new LoggingDecorator(withValidation);

withLogging.SaveProduct("");
withLogging.SaveProduct("Demo product");
