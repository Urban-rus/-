using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.RegularExpressions;

namespace StringsCollection
{
	class Program
	{
		static void Main(string[] args)
		{
			// Словарь "ошибочных слов" 
			Dictionary<string, string> correctionDictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
			{
				{ "првиет", "привет" },
				{ "пирвет", "привет" },
				{ "када", "когда" },
				{ "кароче", "короче" },
				{ "програмирование", "программирование" }
			};

			Console.WriteLine("Приложение для обработки текста и коллекций");
			Console.Write("Введите путь к директории с текстовыми файлами:");
			string directoryPath = Console.ReadLine();

			if (!Directory.Exists(directoryPath))
			{
				Console.WriteLine("Ошибка: Указанная директория не существует.");
				Console.ReadKey();
				return;
			}

			// Получаем все файлы с расширением .txt в папке
			string[] files = Directory.GetFiles(directoryPath, "*.txt");

			if (files.Length == 0)
			{
				Console.WriteLine("В указанной директории файлы формата .txt не найдены.");
				Console.ReadKey();
				return;
			}

			// Регулярное выражение для поиска номеров формата (012) 345-67-89
			string phonePattern = @"\(0(\d{2})\)\s*(\d{3})-(\d{2})-(\d{2})";

			foreach (string filePath in files)
			{
				Console.WriteLine($"\nОбработка файла: {Path.GetFileName(filePath)}");

				try
				{
					
					string content = File.ReadAllText(filePath);

					
					foreach (KeyValuePair<string, string> entry in correctionDictionary)
					{
						
						string wordPattern = @"\b" + Regex.Escape(entry.Key) + @"\b";
						content = Regex.Replace(content, wordPattern, entry.Value, RegexOptions.IgnoreCase);
					}

					// Замена телефонных номеров с помощью регулярного выражения
					string replacementPattern = "+380 $1 $2 $3 $4";
					content = Regex.Replace(content, phonePattern, replacementPattern);

					// Перезаписываем файл с обновленным содержимым
					File.WriteAllText(filePath, content);
					Console.WriteLine($"Файл успешно обработан и сохранен.");
				}
				catch (Exception ex)
				{
					Console.WriteLine($"Ошибка при обработке файла: {ex.Message}");
				}
			}

			Console.WriteLine("\nВсе файлы успешно обработаны!");
			Console.ReadKey();
		}
	}
}