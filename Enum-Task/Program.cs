using Enum_Task;
//Order order = new Order()
//{
//    Status = OrderStatus.Canceled
//};
//order.DisplayStatusMessage();

//Console.WriteLine("1.Send message by email 2.Send message by sms 0.Quit");
//int input = int.Parse(Console.ReadLine());
//switch (input)
//{
//    case 1:
//        Console.WriteLine("Email ilə mesaj göndərilməlidi.");
//        break;
//    case 2:
//        Console.WriteLine("Sms ilə mesaj göndərilməlidi.");
//        break;
//    case 0:
//        Console.WriteLine("proqram sonlanmalıdı.");
//        break;
//    default:
//        Console.WriteLine("Duzgun reqem daxil olunmadi");
//        break;
//}

Vehicle[] vehicles = new Vehicle[]
{
    new Car("BMW","e39",2006), new Bus(15,2010)
};

foreach (var item in vehicles)
{
    item.ShowInfo();
}