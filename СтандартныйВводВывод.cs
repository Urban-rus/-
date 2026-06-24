using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

namespace SnandardInputOutput
{

	// 1. КЛАСС ТЕКСТОВОГО ФАЙЛА С СЕРИАЛИЗАЦИЕЙ

	[Serializable]
	public class TextFile
	{
		public string Content { get; set; }

		// Конструктор по умолчанию (обязателен для XML-сериализации)
		public TextFile()
		{
			Content = string.Empty;
		}

		public TextFile(string content)
		{
			Content = content ?? string.Empty;
		}

		// Бинарное сохранение через классический block using
		public void SaveBinary(string filePath)
		{
			using (var stream = File.Open(filePath, FileMode.Create))
			using (var writer = new BinaryWriter(stream))
			{
				writer.Write(Content);
			}
		}

		// Бинарная загрузка
		public static TextFile LoadBinary(string filePath)
		{
			using (var stream = File.Open(filePath, FileMode.Open))
			using (var reader = new BinaryReader(stream))
			{
				return new TextFile(reader.ReadString());
			}
		}

		// XML Сериализация
		public void SaveXml(string filePath)
		{
			var serializer = new XmlSerializer(typeof(TextFile));
			using (var writer = new StreamWriter(filePath))
			{
				serializer.Serialize(writer, this);
			}
		}

		// XML Десериализация
		public static TextFile LoadXml(string filePath)
		{
			var serializer = new XmlSerializer(typeof(TextFile));
			using (var reader = new StreamReader(filePath))
			{
				return (TextFile)serializer.Deserialize(reader);
			}
		}
	}

	// 2. ПАТТЕРН "MEMENTO" (ХРАНИТЕЛЬ) ДЛЯ ОТКАТА
	
	public class Memento
	{
		public string State { get; }
		public Memento(string state) => State = state;
	}

	public class Caretaker
	{
		private readonly Stack<Memento> _history = new Stack<Memento>();

		public void SaveState(TextFile file)
		{
			_history.Push(new Memento(file.Content));
		}

		public void Undo(TextFile file)
		{
			if (_history.Count > 0)
			{
				var memento = _history.Pop();
				file.Content = memento.State;
				Console.WriteLine("Последнее изменение успешно отменено.");
			}
			else
			{
				Console.WriteLine("Нечего отменять (история изменений пуста)");
			}
		}
	}
	
	// 3. ПОИСК И ИНДЕКСАЦИЯ ФАЙЛОВ

	public class FileSearcher
	{
		// Проверка наличия ключевых слов в файле
		public bool ContainsKeywords(string filePath, string[] keywords)
		{
			if (!File.Exists(filePath)) return false;

			try
			{
				string text = File.ReadAllText(filePath).ToLower();
				return keywords.All(kw => text.Contains(kw.ToLower()));
			}
			catch
			{
				return false; // Защита от ошибок доступа
			}
		}

		// Индексация директории
		public List<string> IndexDirectory(string directoryPath, string[] keywords)
		{
			var matchedFiles = new List<string>();

			if (!Directory.Exists(directoryPath))
			{
				Console.WriteLine("Указанная директория не существует.");
				return matchedFiles;
			}

			// Ищем только в текстовых файлах (.txt)
			var files = Directory.GetFiles(directoryPath, "*.txt", SearchOption.AllDirectories);

			foreach (var file in files)
			{
				if (ContainsKeywords(file, keywords))
				{
					matchedFiles.Add(file);
				}
			}

			return matchedFiles;
		}
	}

	// 4. КОНСОЛЬНЫЙ ИНТЕРФЕЙС ПРИЛОЖЕНИЯ
	
	class Program
	{
		static void Main(string[] args)
		{
			TextFile currentFile = new TextFile();
			Caretaker caretaker = new Caretaker();
			FileSearcher searcher = new FileSearcher();

			while (true)
			{
				Console.Clear();
				Console.WriteLine("КОНСОЛЬНЫЙ РЕДАКТОР ФАЙЛОВ");
				Console.WriteLine($"Текущий текст: \"{currentFile.Content}\"");
				Console.WriteLine("1. Добавить текст");
				Console.WriteLine("2. Отменить действие (Memento)");
				Console.WriteLine("3. Сохранить в XML");
				Console.WriteLine("4. Загрузить из XML");
				Console.WriteLine("5. Сохранить в Бинарный формат");
				Console.WriteLine("6. Загрузить из Бинарного формата");
				Console.WriteLine("7. Найти и индексировать файлы в папке");
				Console.WriteLine("0. Выход");
				Console.Write("\nВыберите пункт меню: ");

				string choice = Console.ReadLine() ?? "";

				switch (choice)
				{
					case "1":
						caretaker.SaveState(currentFile); // Фиксируем состояние в историю
						Console.Write("Введите текст для добавления: ");
						string input = Console.ReadLine() ?? "";
						currentFile.Content += input;
						break;

					case "2":
						caretaker.Undo(currentFile);
						Console.ReadKey();
						break;

					case "3":
						Console.Write("Введите путь/имя XML-файла (например, doc.xml): ");
						string xmlSavePath = Console.ReadLine() ?? "doc.xml";
						currentFile.SaveXml(xmlSavePath);
						Console.WriteLine("Успешно сохранено в XML.");
						Console.ReadKey();
						break;

					case "4":
						Console.Write("Введите путь для загрузки XML-файла: ");
						string xmlLoadPath = Console.ReadLine() ?? "doc.xml";
						if (File.Exists(xmlLoadPath))
						{
							currentFile = TextFile.LoadXml(xmlLoadPath);
							Console.WriteLine("Файл XML успешно загружен.");
						}
						else Console.WriteLine("Указанный файл не найден.");
						Console.ReadKey();
						break;

					case "5":
						Console.Write("Введите путь/имя бинарного файла (например, doc.bin): ");
						string binSavePath = Console.ReadLine() ?? "doc.bin";
						currentFile.SaveBinary(binSavePath);
						Console.WriteLine("Успешно сохранено в бинарном виде.");
						Console.ReadKey();
						break;

					case "6":
						Console.Write("Введите путь для загрузки бинарного файла: ");
						string binLoadPath = Console.ReadLine() ?? "doc.bin";
						if (File.Exists(binLoadPath))
						{
							currentFile = TextFile.LoadBinary(binLoadPath);
							Console.WriteLine("Бинарный файл успешно загружен.");
						}
						else Console.WriteLine("Указанный файл не найден.");
						Console.ReadKey();
						break;

					case "7":
						Console.Write("Укажите путь к папке для индексации: ");
						string dirPath = Console.ReadLine() ?? "";
						Console.Write("Введите ключевые слова через запятую: ");
						string kwInput = Console.ReadLine() ?? "";

						// Парсинг ключевых слов с очисткой от пробелов
						string[] keywords = kwInput.Split(',')
												   .Select(k => k.Trim())
												   .Where(k => !string.IsNullOrEmpty(k))
												   .ToArray();

						Console.WriteLine("\nЗапуск индексации...");
						var results = searcher.IndexDirectory(dirPath, keywords);

						if (results.Count > 0)
						{
							Console.WriteLine("\nНайдены совпадения в следующих файлах:");
							foreach (var file in results)
							{
								Console.WriteLine($"- {file}");
							}
						}
						else
						{
							Console.WriteLine("Файлы, содержащие все указанные слова, не найдены.");
						}
						Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
						Console.ReadKey();
						break;

					case "0":
						return;

					default:
						Console.WriteLine("Неверный выбор. Повторите попытку.");
						Console.ReadKey();
						break;
				}
			}
		}
	}
}