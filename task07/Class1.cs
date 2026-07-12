using System;
using System.Reflection;

namespace task07
{

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Property)]
    public class DisplayNameAttribute : Attribute
    {
        public string DisplayName { get; }

        public DisplayNameAttribute(string displayName)
        {
            DisplayName = displayName;
        }
    }

    [AttributeUsage(AttributeTargets.Class)]
    public class VersionAttribute : Attribute
    {
        public int Major { get; }
        public int Minor { get; }

        public VersionAttribute(int major, int minor)
        {
            Major = major;
            Minor = minor;
        }

        public string GetVersion() => $"{Major}.{Minor}";
    }

    [DisplayName("Пример класса")]
    [Version(1, 0)]
    public class SampleClass
    {
        [DisplayName("Числовое свойство")]
        public int Number { get; set; }

        [DisplayName("Тестовый метод")]
        public void TestMethod()
        {
            Console.WriteLine("Тестовый метод вызван");
        }

        public void WithoutAttributeMethod()
        {
            Console.WriteLine("Метод без атрибута");
        }
    }

    public static class ReflectionHelper
    {
        public static void PrintTypeInfo(Type type)
        {
            if (type == null)
            {
                Console.WriteLine("Тип не указан");
                return;
            }

            Console.WriteLine($"=== Анализ класса: {type.Name} ===\n");

            PrintClassInfo(type);
            PrintPropertiesInfo(type);
            PrintMethodsInfo(type);
        }

        private static void PrintClassInfo(Type type)
        {
            Console.WriteLine("--- Информация о классе ---");

            var displayName = type.GetCustomAttribute<DisplayNameAttribute>();
            if (displayName != null)
            {
                Console.WriteLine($"  Отображаемое имя: {displayName.DisplayName}");
            }
            else
            {
                Console.WriteLine("  Отображаемое имя: не задано");
            }

            var version = type.GetCustomAttribute<VersionAttribute>();
            if (version != null)
            {
                Console.WriteLine($"  Версия: {version.GetVersion()}");
            }
            else
            {
                Console.WriteLine("  Версия: не указана");
            }

            Console.WriteLine();
        }

        private static void PrintPropertiesInfo(Type type)
        {
            Console.WriteLine("--- Свойства ---");

            var properties = type.GetProperties();

            if (!properties.Any())
            {
                Console.WriteLine("  Свойства отсутствуют\n");
                return;
            }

            foreach (var prop in properties)
            {
                var displayName = prop.GetCustomAttribute<DisplayNameAttribute>();
                string display = displayName != null ? displayName.DisplayName : "не задано";
                Console.WriteLine($"  {prop.Name} (Тип: {prop.PropertyType.Name}, DisplayName: {display})");
            }

            Console.WriteLine();
        }

        private static void PrintMethodsInfo(Type type)
        {
            Console.WriteLine("--- Методы ---");

            var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                              .Where(m => !m.IsSpecialName);

            if (!methods.Any())
            {
                Console.WriteLine("  Методы отсутствуют\n");
                return;
            }

            foreach (var method in methods)
            {
                var displayName = method.GetCustomAttribute<DisplayNameAttribute>();
                string display = displayName != null ? displayName.DisplayName : "не задано";

                string parameters = string.Join(", ",
                    method.GetParameters()
                          .Select(p => $"{p.ParameterType.Name} {p.Name}")
                );

                Console.WriteLine($"  {method.Name}({parameters}) -> {method.ReturnType.Name}, DisplayName: {display}");
            }

            Console.WriteLine();
        }
    }
}
