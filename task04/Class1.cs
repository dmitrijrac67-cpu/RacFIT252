using System.Reflection.Emit;

namespace task04
{
    public interface ISpaceship
    {
        void MoveForward();      // Движение вперед
        void Rotate(int angle);  // Поворот на угол (градусы)
        void Fire();             // Выстрел ракетой
        int Speed { get; }       // Скорость корабля
        int FirePower { get; }   // Мощность выстрела
    }
    public class Cruiser : ISpaceship
    {
        public int Speed { get; }
        public int FirePower { get; }

        public Cruiser()
        {
            Speed = 50;
            FirePower = 100;
        }
        public void MoveForward()
        {
            Console.WriteLine($"полетели вперёд со скоростью {Speed}");
        }
        public void Rotate(int angle)
        {
            Console.WriteLine($"поворот на {angle} градусов");
        }
        public void Fire()
        {
            Console.WriteLine($"выстрел мощности {FirePower}");
        }

    }
    public class Fighter : ISpaceship
    {
        public int Speed { get; }
        public int FirePower { get; }

        public Fighter()
        {
            Speed = 75;
            FirePower = 150;
        }
        public void MoveForward()
        {
            Console.WriteLine($"полетели вперёд со скоростью {Speed}");
        }
        public void Rotate(int angle)
        {
            Console.WriteLine($"поворот на {angle} градусов");
        }
        public void Fire()
        {
            Console.WriteLine($"выстрел мощности {FirePower}");
        }
    }
}
