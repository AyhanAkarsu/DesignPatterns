// Sipariş türleri ve ödeme yöntemlerini birbirinden bağımsız değiştirir.
using BridgePattern.Abstractions.Order;
using BridgePattern.Abstractions.Payment;
using BridgePattern.Concreate.OrderType;
using BridgePattern.Concreate.Payment;


IPaymentMethod creditCard = new CreditCardPayment();
IPaymentMethod paypal = new PaypalPayment();

Order mobileOrder = new MobileOrder(paypal);
Order onlineOrder = new OnlineOrder(creditCard);

mobileOrder.ProcessOrder(200);
onlineOrder.ProcessOrder(300);
