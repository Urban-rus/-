using System;

namespace OperatorOverloading
{

	// 1. ПОЛЬЗОВАТЕЛЬСКИЕ ИСКЛЮЧЕНИЯ
	
	public class MatrixSizeException : Exception
	{
		public MatrixSizeException(string message) : base(message) { }
	}

	public class MatrixInversionException : Exception
	{
		public MatrixInversionException(string message) : base(message) { }
	}

	// 2. ИНТЕРФЕЙС ДЛЯ ПАТТЕРНА «ПРОТОТИП»
	
	public interface IMatrixPrototype
	{
		SquareMatrix DeepCopy();
	}

	// 3. КЛАСС КВАДРАТНАЯ МАТРИЦА
	
	public class SquareMatrix : IMatrixPrototype, IComparable<SquareMatrix>
	{
		private double[,] data;
		public int Size { get; }

		// Конструктор по размеру
		public SquareMatrix(int size)
		{
			if (size <= 0) throw new MatrixSizeException("Размер матрицы должен быть больше нуля.");
			Size = size;
			data = new double[size, size];
		}

		// Конструктор со случайной генерацией
		public SquareMatrix(int size, double minValue, double maxValue) : this(size)
		{
			Random rand = new Random();
			for (int i = 0; i < Size; i++)
			{
				for (int j = 0; j < Size; j++)
				{
					data[i, j] = Math.Round(minValue + rand.NextDouble() * (maxValue - minValue), 1);
				}
			}
		}

		// Индексатор
		public double this[int row, int col]
		{
			get => data[row, col];
			set => data[row, col] = value;
		}

		// Паттерн Прототип
		public SquareMatrix DeepCopy()
		{
			SquareMatrix copy = new SquareMatrix(this.Size);
			for (int i = 0; i < Size; i++)
			{
				for (int j = 0; j < Size; j++)
				{
					copy[i, j] = this[i, j];
				}
			}
			return copy;
		}

		// Нахождение детерминанта
		public double GetDeterminant()
		{
			return CalculateDeterminant(this.data, Size);
		}

		private double CalculateDeterminant(double[,] matrix, int n)
		{
			if (n == 1) return matrix[0, 0];
			if (n == 2) return matrix[0, 0] * matrix[1, 1] - matrix[0, 1] * matrix[1, 0];

			double det = 0;
			double[,] submatrix = new double[n, n];

			for (int x = 0; x < n; x++)
			{
				int subi = 0;
				for (int i = 1; i < n; i++)
				{
					int subj = 0;
					for (int j = 0; j < n; j++)
					{
						if (j == x) continue;
						submatrix[subi, subj] = matrix[i, j];
						subj++;
					}
					subi++;
				}
				det += Math.Pow(-1, x) * matrix[0, x] * CalculateDeterminant(submatrix, n - 1);
			}
			return det;
		}

		// Метод союзной матрицы
		public SquareMatrix GetInverse()
		{
			double det = GetDeterminant();
			if (Math.Abs(det) < 1e-9)
				throw new MatrixInversionException("Матрица вырожденная (детерминант равен 0). Обратная матрица не существует.");

			SquareMatrix inverse = new SquareMatrix(Size);
			if (Size == 1)
			{
				inverse[0, 0] = 1.0 / data[0, 0];
				return inverse;
			}

			// транспонированная матрица алгебраических дополнений
			for (int i = 0; i < Size; i++)
			{
				for (int j = 0; j < Size; j++)
				{
					double adjElement = GetAlgebraicComplement(i, j);
					
					inverse[j, i] = Math.Round(adjElement / det, 3);
				}
			}
			return inverse;
		}

		private double GetAlgebraicComplement(int row, int col)
		{
			double[,] submatrix = new double[Size - 1, Size - 1];
			int subi = 0;
			for (int i = 0; i < Size; i++)
			{
				if (i == row) continue;
				int subj = 0;
				for (int j = 0; j < Size; j++)
				{
					if (j == col) continue;
					submatrix[subi, subj] = data[i, j];
					subj++;
				}
				subi++;
			}
			return Math.Pow(-1, row + col) * CalculateDeterminant(submatrix, Size - 1);
		}

		// 4. ПЕРЕГРУЗКА ОПЕРАТОРОВ

		// Оператор +
		public static SquareMatrix operator +(SquareMatrix a, SquareMatrix b)
		{
			if (a.Size != b.Size) throw new MatrixSizeException("Для сложения матрицы должны быть одинакового размера.");
			SquareMatrix result = new SquareMatrix(a.Size);
			for (int i = 0; i < a.Size; i++)
				for (int j = 0; j < a.Size; j++)
					result[i, j] = a[i, j] + b[i, j];
			return result;
		}

		// Оператор * (Умножение матриц)
		public static SquareMatrix operator *(SquareMatrix a, SquareMatrix b)
		{
			if (a.Size != b.Size) throw new MatrixSizeException("Для умножения матрицы должны быть одинакового размера.");
			SquareMatrix result = new SquareMatrix(a.Size);
			for (int i = 0; i < a.Size; i++)
			{
				for (int j = 0; j < a.Size; j++)
				{
					result[i, j] = 0;
					for (int k = 0; k < a.Size; k++)
						result[i, j] += a[i, k] * b[k, j];
					result[i, j] = Math.Round(result[i, j], 2);
				}
			}
			return result;
		}

		// Операторы сравнения (по детерминанту)
		public static bool operator >(SquareMatrix a, SquareMatrix b) => a.GetDeterminant() > b.GetDeterminant();
		public static bool operator <(SquareMatrix a, SquareMatrix b) => a.GetDeterminant() < b.GetDeterminant();
		public static bool operator >=(SquareMatrix a, SquareMatrix b) => a.GetDeterminant() >= b.GetDeterminant();
		public static bool operator <=(SquareMatrix a, SquareMatrix b) => a.GetDeterminant() <= b.GetDeterminant();

		public static bool operator ==(SquareMatrix a, SquareMatrix b)
		{
			if (ReferenceEquals(a, b)) return true;
			if (a is null || b is null) return false;
			if (a.Size != b.Size) return false;
			for (int i = 0; i < a.Size; i++)
				for (int j = 0; j < a.Size; j++)
					if (Math.Abs(a[i, j] - b[i, j]) > 1e-9) return false;
			return true;
		}

		public static bool operator !=(SquareMatrix a, SquareMatrix b) => !(a == b);

		// Операторы истинности
		public static bool operator true(SquareMatrix m) => Math.Abs(m.GetDeterminant()) > 1e-9;
		public static bool operator false(SquareMatrix m) => Math.Abs(m.GetDeterminant()) < 1e-9;

		// Неявное приведение типов 
		public static implicit operator SquareMatrix(double[,] array)
		{
			int rows = array.GetLength(0);
			int cols = array.GetLength(1);
			if (rows != cols) throw new MatrixSizeException("Массив должен быть квадратным для приведения типов.");
			SquareMatrix m = new SquareMatrix(rows);
			for (int i = 0; i < rows; i++)
				for (int j = 0; j < cols; j++)
					m[i, j] = array[i, j];
			return m;
		}

		// 5. СИСТЕМНЫЕ МЕТОДЫ И ИНТЕРФЕЙСЫ
		
		public int CompareTo(SquareMatrix other)
		{
			if (other == null) return 1;
			return this.GetDeterminant().CompareTo(other.GetDeterminant());
		}

		public override bool Equals(object obj)
		{
			return obj is SquareMatrix matrix && this == matrix;
		}

		public override int GetHashCode()
		{
			// алгоритм вычисления хэша для коллекций
			int hash = 17;

			// размер матрицы
			hash = hash * 31 + Size.GetHashCode();

			// все элементы матрицы
			foreach (double item in data)
			{
				hash = hash * 31 + item.GetHashCode();
			}

			return hash;
		}

		public override string ToString()
		{
			string result = "";
			for (int i = 0; i < Size; i++)
			{
				for (int j = 0; j < Size; j++)
				{
					result += $"{this[i, j],8}\t";
				}
				result += "\n";
			}
			return result;
		}
	}

	// 6. ТЕСТОВОЕ ПРИЛОЖЕНИЕ (МАТРИЧНЫЙ КАЛЬКУЛЯТОР)
	
	class Program
	{
		static void Main(string[] args)
		{
			Console.WriteLine("Матричный калькулятор");

			// Инициализация двух случайных матриц размера 3x3
			SquareMatrix m1 = new SquareMatrix(3, -5, 5);
			SquareMatrix m2 = new SquareMatrix(3, -5, 5);

			Console.WriteLine("Матрица А (сгенерирована случайно):");
			Console.WriteLine(m1);
			Console.WriteLine($"Детерминант А: {m1.GetDeterminant():F2}");
			Console.WriteLine(m1 ? "Матрица А: Невырожденная (true)" : "Матрица А: Вырожденная (false)");

			Console.WriteLine("\nМатрица Б (сгенерирована случайно):");
			Console.WriteLine(m2);
			Console.WriteLine($"Детерминант Б: {m2.GetDeterminant():F2}");

			Console.WriteLine("\nДемонстрация работы операторов");
			try
			{
				// Сложение
				SquareMatrix sum = m1 + m2;
				Console.WriteLine("Операция А + Б:");
				Console.WriteLine(sum);

				// Умножение
				SquareMatrix product = m1 * m2;
				Console.WriteLine("Операция А * Б:");
				Console.WriteLine(product);

				// Сравнения
				Console.WriteLine($"А > Б : {m1 > m2}");
				Console.WriteLine($"А == Б: {m1 == m2}");

				// Обратная матрица
				Console.WriteLine("\nОбратная матрица для А:");
				Console.WriteLine(m1.GetInverse());

				// Прототип (Глубокое копирование)
				Console.WriteLine("Создаем глубокую копию матрицы А (Паттерн Прототип)...");
				SquareMatrix copyOfM1 = m1.DeepCopy();
				Console.WriteLine($"Копия равна оригиналу? (==): {m1 == copyOfM1}");

				// Замена элемента в копии
				copyOfM1[0, 0] += 100;
				Console.WriteLine("\nИзменили элемент [0,0] в копии на +100. Проверяем равенство:");
				Console.WriteLine($"Копия теперь равна оригиналу? (==): {m1 == copyOfM1}");

				// Демонстрация обработки исключений размеров
				Console.WriteLine("\nПопытка сложить матрицы разных размеров для вызова кастомного Exception:");
				SquareMatrix smallMatrix = new SquareMatrix(2, 1, 5);
				SquareMatrix broken = m1 + smallMatrix; 
			}
			catch (MatrixSizeException ex)
			{
				Console.WriteLine($"ПЕРЕХВАЧЕНО ИСКЛЮЧЕНИЕ РАЗМЕРА: {ex.Message}");
			}
			catch (MatrixInversionException ex)
			{
				Console.WriteLine($"ПЕРЕХВАЧЕНО ИСКЛЮЧЕНИЕ ОБРАТНОЙ МАТРИЦЫ: {ex.Message}");
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Общая ошибка: {ex.Message}");
			}

			Console.ReadLine();
		}
	}
}