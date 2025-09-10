namespace Lab1
{
    internal class Program
    {
        static void Main()
        {
            Console.Write("Введите расстояние (в км), которое проехал автомобиль: ");
            double distance = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введите скорость (в км/ч) автомобиля: ");
            double speed = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введите время (в ч), затраченное на ремонт: ");
            double time = Convert.ToDouble(Console.ReadLine());

            double travelTime = distance / speed;
            double totalTime = time + travelTime;
            double averageSpeed = distance / totalTime;

            Console.WriteLine($"Время в дороге без ремонта: {travelTime:F3}ч");
            Console.WriteLine($"Общее время с учетом ремонта: {totalTime:F3}ч");
            Console.WriteLine($"Средняя скорость: {averageSpeed:F3}км/ч");
        }
    }
}
