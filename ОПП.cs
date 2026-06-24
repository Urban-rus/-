using System;
using System.Collections.Generic;

namespace Zoo
{
	
	// 1. БАЗОВЫЙ КЛАСС (АБСТРАКТНЫЙ)
	
	public abstract class Animal
	{
		// Общие характеристики для всех животных
		public string Name { get; set; }
		public int Age { get; set; }
		public string Habitat { get; set; }
		public string DietType { get; set; }
		public double Weight { get; set; } 

		// Конструктор базового класса
		protected Animal(string name, int age, string habitat, string dietType, double weight)
		{
			Name = name;
			Age = age;
			Habitat = habitat;
			DietType = dietType;
			Weight = weight;
		}

		// Виртуальный метод для переопределения в наследниках
		public virtual string GetInfo()
		{
			return $"Кличка: {Name}, Возраст: {Age}, Среда: {Habitat}, Питание: {DietType}, Вес: {Weight} кг";
		}
	}

	// 2. КЛАССЫ-НАСЛЕДНИКИ
	

	// Млекопитающее
	public class Mammal : Animal
	{
		public bool HasFur { get; set; }

		public Mammal(string name, int age, string habitat, string dietType, double weight, bool hasFur)
			: base(name, age, habitat, dietType, weight)
		{
			HasFur = hasFur;
		}

		public override string GetInfo()
		{
			string furInfo = HasFur ? "есть" : "нет";
			return $"{base.GetInfo()}, Тип: Млекопитающее, Шерсть: {furInfo}";
		}
	}

	// Птица
	public class Bird : Animal
	{
		public double WingSpan { get; set; }

		public Bird(string name, int age, string habitat, string dietType, double weight, double wingSpan)
			: base(name, age, habitat, dietType, weight)
		{
			WingSpan = wingSpan;
		}

		public override string GetInfo()
		{
			return $"{base.GetInfo()}, Тип: Птица, Размах крыльев: {WingSpan} м";
		}
	}

	// Рыба
	public class Fish : Animal
	{
		public string WaterType { get; set; } // пресная/морская

		public Fish(string name, int age, string habitat, string dietType, double weight, string waterType)
			: base(name, age, habitat, dietType, weight)
		{
			WaterType = waterType;
		}

		public override string GetInfo()
		{
			return $"{base.GetInfo()}, Тип: Рыба, Вода: {WaterType}";
		}
	}

	// Пресмыкающееся
	public class Reptile : Animal
	{
		public bool IsVenomous { get; set; }

		public Reptile(string name, int age, string habitat, string dietType, double weight, bool isVenomous)
			: base(name, age, habitat, dietType, weight)
		{
			IsVenomous = isVenomous;
		}

		public override string GetInfo()
		{
			string venomousInfo = IsVenomous ? "Да" : "Нет";
			return $"{base.GetInfo()}, Тип: Пресмыкающееся, Ядовитость: {venomousInfo}";
		}
	}

	// Земноводное
	public class Amphibian : Animal
	{
		public string SkinMoisture { get; set; }

		public Amphibian(string name, int age, string habitat, string dietType, double weight, string skinMoisture)
			: base(name, age, habitat, dietType, weight)
		{
			SkinMoisture = skinMoisture;
		}

		public override string GetInfo()
		{
			return $"{base.GetInfo()}, Тип: Земноводное, Влажность кожи: {SkinMoisture}";
		}
	}

	// 4. МЕНЕДЖЕР ЖИВОТНЫХ (ПАТТЕРН SINGLETON)

	public class AnimalManager
	{
		private static AnimalManager _instance;
		private readonly List<Animal> _animals;

		// Закрытый конструктор
		private AnimalManager()
		{
			_animals = new List<Animal>();
		}

		// Глобальная точка доступа
		public static AnimalManager Instance
		{
			get
			{
				if (_instance == null)
				{
					_instance = new AnimalManager();
				}
				return _instance;
			}
		}

		// Добавление животного в список
		public void AddAnimal(Animal animal)
		{
			if (animal != null)
			{
				_animals.Add(animal);
				Console.WriteLine($"\n[Успех] {animal.Name} успешно добавлен(а) в менеджер!");
			}
		}

		// Вывод информации обо всех животных
		public void PrintAllAnimals()
		{
			if (_animals.Count == 0)
			{
				Console.WriteLine("\nСписок животных пока пуст.");
				return;
			}

			Console.WriteLine("\nСписок всех животных в зоопарке");
			for (int i = 0; i < _animals.Count; i++)
			{
				Console.WriteLine($"[{i}] {_animals[i].GetInfo()}");
			}
		}

		// Вывод информации о конкретном животном по индексу
		public void PrintAnimalByIndex(int index)
		{
			if (index >= 0 && index < _animals.Count)
			{
				Console.WriteLine($"\nНайдено животное: {_animals[index].GetInfo()}");
			}
			else
			{
				Console.WriteLine("\n[Ошибка] Животного с таким индексом не существует.");
			}
		}
	}

	
	// 5. ТОЧКА ВХОДА (КОНСОЛЬНОЕ МЕНЮ)
	
	class Program
	{
		static void Main(string[] args)
		{
			// Получаем единственный экземпран менеджера
			AnimalManager manager = AnimalManager.Instance;

			// Демонстрационное добавление нескольких начальных объектов
			manager.AddAnimal(new Mammal("Альфонс", 5, "лес", "хищник", 4.5, true));
			manager.AddAnimal(new Bird("Ерофей", 2, "джунгли", "травоядное", 0.3, 0.45));
			manager.AddAnimal(new Fish("Ралли", 1, "водоём", "всеядное", 0.1, "морская"));

			bool isRunning = true;
			while (isRunning)
			{
				Console.WriteLine("\nГЛАВНОЕ МЕНЮ");
				Console.WriteLine("1. Показать всех животных");
				Console.WriteLine("2. Показать животное по индексу");
				Console.WriteLine("3. Добавить новое животное");
				Console.WriteLine("4. Выйти из программы");
				Console.Write("Выберите пункт меню: ");

				string choice = Console.ReadLine();
				switch (choice)
				{
					case "1":
						manager.PrintAllAnimals();
						break;

					case "2":
						Console.Write("Введите индекс животного:");
						if (int.TryParse(Console.ReadLine(), out int idx))
						{
							manager.PrintAnimalByIndex(idx);
						}
						else
						{
							Console.WriteLine("[Ошибка] Введено не число.");
						}
						break;

					case "3":
						AddNewAnimalMenu(manager);
						break;

					case "4":
						isRunning = false;
						Console.WriteLine("Программа завершена");
						break;

					default:
						Console.WriteLine("[Ошибка] Некорректный выбор. Попробуйте снова.");
						break;
				}
			}
		}

		// Подменю для интерактивного создания и добавления животного нужного подтипа
		static void AddNewAnimalMenu(AnimalManager manager)
		{
			Console.WriteLine("\nВыберите тип нового животного");
			Console.WriteLine("1. Млекопитающее");
			Console.WriteLine("2. Птица");
			Console.WriteLine("3. Рыба");
			Console.WriteLine("4. Пресмыкающееся");
			Console.WriteLine("5. Земноводное");
			Console.Write("Ваш выбор: ");
			string typeChoice = Console.ReadLine();

			if (typeChoice != "1" && typeChoice != "2" && typeChoice != "3" && typeChoice != "4" && typeChoice != "5")
			{
				Console.WriteLine("[Ошибка] Неверный тип.");
				return;
			}

			// Ввод общих параметров с базовой валидацией
			Console.Write("Введите кличку:");
			string name = Console.ReadLine();

			Console.Write("Введите возраст:");
			if (!int.TryParse(Console.ReadLine(), out int age) || age < 0)
			{
				Console.WriteLine("[Ошибка] Некорректный возраст");
				return;
			}

			Console.Write("Введите среду обитания (например: лес, водоём):");
			string habitat = Console.ReadLine();

			Console.Write("Введите тип питания (например: хищник, травоядное):");
			string dietType = Console.ReadLine();

			Console.Write("Введите вес в кг:");
			if (!double.TryParse(Console.ReadLine(), out double weight) || weight < 0)
			{
				Console.WriteLine("[Ошибка] Некорректный вес.");
				return;
			}

			// Специфичные свойства подтипов
			switch (typeChoice)
			{
				case "1": // Млекопитающее
					Console.Write("Есть ли шерсть? (да/нет): ");
					bool hasFur = Console.ReadLine().Trim().ToLower() == "да";
					manager.AddAnimal(new Mammal(name, age, habitat, dietType, weight, hasFur));
					break;

				case "2": // Птица
					Console.Write("Введите размах крыльев (в метрах): ");
					if (double.TryParse(Console.ReadLine(), out double wingSpan))
					{
						manager.AddAnimal(new Bird(name, age, habitat, dietType, weight, wingSpan));
					}
					else Console.WriteLine("[Ошибка] Неверный формат размаха.");
					break;

				case "3": // Рыба
					Console.Write("Тип воды (пресная/морская): ");
					string waterType = Console.ReadLine();
					manager.AddAnimal(new Fish(name, age, habitat, dietType, weight, waterType));
					break;

				case "4": // Пресмыкающееся
					Console.Write("Оно ядовитое? (да/нет): ");
					bool isVenomous = Console.ReadLine().Trim().ToLower() == "да";
					manager.AddAnimal(new Reptile(name, age, habitat, dietType, weight, isVenomous));
					break;

				case "5": // Земноводное
					Console.Write("Влажность кожи (например: сухая, влажная): ");
					string moisture = Console.ReadLine();
					manager.AddAnimal(new Amphibian(name, age, habitat, dietType, weight, moisture));
					break;
			}
		}
	}
}