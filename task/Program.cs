using System;
using System.Collections.Generic;

namespace CarService
{
    class Car
    {
        public int Id { get; set; }
        public string Number { get; set; }
    }

    class Mechanic
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    class Repair
    {
        public int Id { get; set; }
        public int CarId { get; set; }
        public int CustomerId { get; set; }
        public int MechanicId { get; set; }
        public string Description { get; set; }
    }

    class Program
    {
        static List<Car> cars = new List<Car>();
        static List<Mechanic> mechanics = new List<Mechanic>();
        static List<Customer> customers = new List<Customer>();
        static List<Repair> repairs = new List<Repair>();

        static int carId = 1;
        static int mechanicId = 1;
        static int customerId = 1;
        static int repairId = 1;

        static void Main()
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("=== АВТОСЕРВИС ===\n");

                Console.WriteLine("1. Добавить автомобиль");
                Console.WriteLine("2. Добавить мастера");
                Console.WriteLine("3. Добавить клиента");
                Console.WriteLine("4. Добавить ремонт");
                Console.WriteLine("5. Показать ремонты");
                Console.WriteLine("6. Подсчитать ремонты мастера");
                Console.WriteLine("0. Выход");

                Console.Write("\nВыбор: ");
                string choice = Console.ReadLine();

                if (choice == "1") AddCar();
                else if (choice == "2") AddMechanic();
                else if (choice == "3") AddCustomer();
                else if (choice == "4") AddRepair();
                else if (choice == "5") ShowRepairs();
                else if (choice == "6") CountRepairsByMechanic();
                else if (choice == "0") break;

                Console.WriteLine("\nEnter...");
                Console.ReadLine();
            }
        }

        static void AddCar()
        {
            Console.Write("Номер автомобиля: ");
            string number = Console.ReadLine();

            cars.Add(new Car
            {
                Id = carId++,
                Number = number
            });

            Console.WriteLine("Автомобиль добавлен!");
        }

        static void AddMechanic()
        {
            Console.Write("Имя мастера: ");
            string name = Console.ReadLine();

            mechanics.Add(new Mechanic
            {
                Id = mechanicId++,
                Name = name
            });

            Console.WriteLine("Мастер добавлен!");
        }

        static void AddCustomer()
        {
            Console.Write("Имя клиента: ");
            string name = Console.ReadLine();

            customers.Add(new Customer
            {
                Id = customerId++,
                Name = name
            });

            Console.WriteLine("Клиент добавлен!");
        }

        static void AddRepair()
        {
            Console.Write("ID автомобиля: ");
            int car = int.Parse(Console.ReadLine());

            Console.Write("ID клиента: ");
            int customer = int.Parse(Console.ReadLine());

            Console.Write("ID мастера: ");
            int mechanic = int.Parse(Console.ReadLine());

            Console.Write("Описание ремонта: ");
            string description = Console.ReadLine();

            repairs.Add(new Repair
            {
                Id = repairId++,
                CarId = car,
                CustomerId = customer,
                MechanicId = mechanic,
                Description = description
            });

            Console.WriteLine("Ремонт добавлен!");
        }

        static void ShowRepairs()
        {
            Console.WriteLine("\n=== РЕМОНТЫ ===");

            foreach (var repair in repairs)
            {
                Console.WriteLine(
                    $"ID:{repair.Id} | Авто:{repair.CarId} | Клиент:{repair.CustomerId} | Мастер:{repair.MechanicId} | {repair.Description}");
            }
        }

        static void CountRepairsByMechanic()
        {
            Console.Write("ID мастера: ");
            int mechanicId = int.Parse(Console.ReadLine());

            int count = 0;

            foreach (var repair in repairs)
            {
                if (repair.MechanicId == mechanicId)
                {
                    count++;
                }
            }

            Console.WriteLine("Количество ремонтов: " + count);
        }
    }
}