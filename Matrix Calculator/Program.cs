using System;

class MatrixCalculator
{
    static void Main()
    {
        Console.WriteLine("КАЛЬКУЛЯТОР МАТРИЦ");
        
        int[,] matrixA = null;
        int[,] matrixB = null;
        
        while (true)
        {
            Console.WriteLine("\nГЛАВНОЕ МЕНЮ");
            Console.WriteLine("1. Создать матрицы");
            Console.WriteLine("2. Заполнить матрицы");
            Console.WriteLine("3. Сложение матриц");
            Console.WriteLine("4. Умножение матриц");
            Console.WriteLine("5. Детерминант матрицы");
            Console.WriteLine("6. Обратная матрица");
            Console.WriteLine("7. Транспонирование матриц");
            Console.WriteLine("8. Решение системы уравнений");
            Console.WriteLine("9. Показать матрицы");
            Console.WriteLine("0. Выход");
            
            Console.Write("Выберите операцию: ");
            string choice = Console.ReadLine();
            
            switch (choice)
            {
                case "1":
                    matrixA = CreateMatrix("A");
                    matrixB = CreateMatrix("B");
                    break;
                case "2":
                    if (matrixA == null || matrixB == null)
                    {
                        Console.WriteLine("Сначала создайте матрицы!");
                        break;
                    }
                    FillMatrices(ref matrixA, ref matrixB);
                    break;
                case "3":
                    if (matrixA == null || matrixB == null)
                    {
                        Console.WriteLine("Сначала создайте и заполните матрицы!");
                        break;
                    }
                    AddMatrices(matrixA, matrixB);
                    break;
                case "4":
                    if (matrixA == null || matrixB == null)
                    {
                        Console.WriteLine("Сначала создайте и заполните матрицы!");
                        break;
                    }
                    MultiplyMatrices(matrixA, matrixB);
                    break;
                case "5":
                    if (matrixA == null)
                    {
                        Console.WriteLine("Сначала создайте матрицу A!");
                        break;
                    }
                    Determinant(matrixA);
                    break;
                case "6":
                    if (matrixA == null)
                    {
                        Console.WriteLine("Сначала создайте матрицу A!");
                        break;
                    }
                    InverseMatrix(matrixA);
                    break;
                case "7":
                    if (matrixA == null)
                    {
                        Console.WriteLine("Сначала создайте матрицу A!");
                        break;
                    }
                    TransposeMatrices(matrixA, matrixB);
                    break;
                case "8":
                    if (matrixA == null)
                    {
                        Console.WriteLine("Сначала создайте матрицу A!");
                        break;
                    }
                    SolveSystem(matrixA);
                    break;
                case "9":
                    ShowMatrices(matrixA, matrixB);
                    break;
                case "0":
                    Console.WriteLine("Выход из программы...");
                    return;
                default:
                    Console.WriteLine("Неверный выбор!");
                    break;
            }
        }
    }
    
    // 1. Создание матриц
    static int[,] CreateMatrix(string name)
    {
        Console.WriteLine($"\nСОЗДАНИЕ МАТРИЦЫ {name}");
        Console.Write("Введите количество строк: ");
        int rows = int.Parse(Console.ReadLine());
        Console.Write("Введите количество столбцов: ");
        int cols = int.Parse(Console.ReadLine());
        
        int[,] matrix = new int[rows, cols];
        Console.WriteLine($"Матрица {name} создана: {rows}x{cols}");
        return matrix;
    }
    
    // 2. Заполнение матриц
    static void FillMatrices(ref int[,] matrixA, ref int[,] matrixB)
    {
        Console.WriteLine("\nЗАПОЛНЕНИЕ МАТРИЦ");
        Console.WriteLine("1. Заполнить с клавиатуры");
        Console.WriteLine("2. Заполнить случайными числами");
        Console.Write("Выберите способ: ");
        string choice = Console.ReadLine();
        
        if (choice == "1")
        {
            FillMatrixFromKeyboard(ref matrixA, "A");
            FillMatrixFromKeyboard(ref matrixB, "B");
        }
        else if (choice == "2")
        {
            FillMatrixRandom(ref matrixA, "A");
            FillMatrixRandom(ref matrixB, "B");
        }
        else
        {
            Console.WriteLine("Неверный выбор!");
        }
    }
    
    static void FillMatrixFromKeyboard(ref int[,] matrix, string name)
    {
        Console.WriteLine($"\nЗАПОЛНЕНИЕ МАТРИЦЫ {name} С КЛАВИАТУРЫ");
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"Введите элемент [{i},{j}]: ");
                matrix[i, j] = int.Parse(Console.ReadLine());
            }
        }
        Console.WriteLine($"Матрица {name} заполнена:");
        PrintMatrix(matrix);
    }
    
    static void FillMatrixRandom(ref int[,] matrix, string name)
    {
        Console.WriteLine($"\nЗАПОЛНЕНИЕ МАТРИЦЫ {name} СЛУЧАЙНЫМИ ЧИСЛАМИ");
        Console.Write("Введите минимальное значение: ");
        int min = int.Parse(Console.ReadLine());
        Console.Write("Введите максимальное значение: ");
        int max = int.Parse(Console.ReadLine());
        
        Random rnd = new Random();
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                matrix[i, j] = rnd.Next(min, max + 1);
            }
        }
        Console.WriteLine($"Матрица {name} заполнена:");
        PrintMatrix(matrix);
    }
    
    // 3. Сложение матриц
    static void AddMatrices(int[,] A, int[,] B)
    {
        Console.WriteLine("\nСЛОЖЕНИЕ МАТРИЦ");
        
        if (A.GetLength(0) != B.GetLength(0) || A.GetLength(1) != B.GetLength(1))
        {
            Console.WriteLine("ОШИБКА: Невозможно сложить матрицы - размерности не совпадают!");
            Console.WriteLine($"Размер A: {A.GetLength(0)}x{A.GetLength(1)}");
            Console.WriteLine($"Размер B: {B.GetLength(0)}x{B.GetLength(1)}");
            return;
        }
        
        int rows = A.GetLength(0);
        int cols = A.GetLength(1);
        int[,] result = new int[rows, cols];
        
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                result[i, j] = A[i, j] + B[i, j];
            }
        }
        
        Console.WriteLine("Матрица A:");
        PrintMatrix(A);
        Console.WriteLine("Матрица B:");
        PrintMatrix(B);
        Console.WriteLine("Результат сложения A + B:");
        PrintMatrix(result);
    }
    
    // 4. Умножение матриц
    static void MultiplyMatrices(int[,] A, int[,] B)
    {
        Console.WriteLine("\nУМНОЖЕНИЕ МАТРИЦ");
        
        if (A.GetLength(1) != B.GetLength(0))
        {
            Console.WriteLine("ОШИБКА: Невозможно умножить матрицы - несовместимые размерности!");
            Console.WriteLine($"A имеет {A.GetLength(1)} столбцов, B имеет {B.GetLength(0)} строк");
            return;
        }
        
        int rows = A.GetLength(0);
        int cols = B.GetLength(1);
        int common = A.GetLength(1);
        int[,] result = new int[rows, cols];
        
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                for (int k = 0; k < common; k++)
                {
                    result[i, j] += A[i, k] * B[k, j];
                }
            }
        }
        
        Console.WriteLine("Матрица A:");
        PrintMatrix(A);
        Console.WriteLine("Матрица B:");
        PrintMatrix(B);
        Console.WriteLine("Результат умножения A × B:");
        PrintMatrix(result);
    }
    
    // 5. Детерминант матрицы
    static void Determinant(int[,] matrix)
    {
        Console.WriteLine("\nВЫЧИСЛЕНИЕ ДЕТЕРМИНАНТА");
        
        if (matrix.GetLength(0) != matrix.GetLength(1))
        {
            Console.WriteLine("ОШИБКА: Невозможно вычислить детерминант - матрица не квадратная!");
            Console.WriteLine($"Размер матрицы: {matrix.GetLength(0)}x{matrix.GetLength(1)}");
            return;
        }
        
        int size = matrix.GetLength(0);
        double det = CalculateDeterminant(matrix);
        
        Console.WriteLine("Матрица:");
        PrintMatrix(matrix);
        Console.WriteLine($"Детерминант: {det}");
    }
    
    static double CalculateDeterminant(int[,] matrix)
    {
        int n = matrix.GetLength(0);
        
        if (n == 1) return matrix[0, 0];
        if (n == 2) return matrix[0, 0] * matrix[1, 1] - matrix[0, 1] * matrix[1, 0];
        
        double det = 0;
        for (int j = 0; j < n; j++)
        {
            det += matrix[0, j] * Math.Pow(-1, j) * CalculateDeterminant(GetMinor(matrix, 0, j));
        }
        return det;
    }
    
    static int[,] GetMinor(int[,] matrix, int row, int col)
    {
        int n = matrix.GetLength(0);
        int[,] minor = new int[n - 1, n - 1];
        
        int r = 0;
        for (int i = 0; i < n; i++)
        {
            if (i == row) continue;
            int c = 0;
            for (int j = 0; j < n; j++)
            {
                if (j == col) continue;
                minor[r, c] = matrix[i, j];
                c++;
            }
            r++;
        }
        return minor;
    }
    
    // 6. Обратная матрица
    static void InverseMatrix(int[,] matrix)
    {
        Console.WriteLine("\nВЫЧИСЛЕНИЕ ОБРАТНОЙ МАТРИЦЫ");
        
        if (matrix.GetLength(0) != matrix.GetLength(1))
        {
            Console.WriteLine("ОШИБКА: Невозможно найти обратную матрицу - матрица не квадратная!");
            return;
        }
        
        double det = CalculateDeterminant(matrix);
        if (det == 0)
        {
            Console.WriteLine("ОШИБКА: Невозможно найти обратную матрицу - детерминант равен 0!");
            return;
        }
        
        int n = matrix.GetLength(0);
        double[,] inverse = new double[n, n];
        
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                double cofactor = Math.Pow(-1, i + j) * CalculateDeterminant(GetMinor(matrix, i, j));
                inverse[j, i] = cofactor / det; // транспонирование
            }
        }
        
        Console.WriteLine("Исходная матрица:");
        PrintMatrix(matrix);
        Console.WriteLine($"Детерминант: {det}");
        Console.WriteLine("Обратная матрица:");
        PrintDoubleMatrix(inverse);
    }
    
    // 7. Транспонирование матриц
    static void TransposeMatrices(int[,] A, int[,] B)
    {
        Console.WriteLine("\nТРАНСПОНИРОВАНИЕ МАТРИЦ");
        
        Console.WriteLine("Матрица A:");
        PrintMatrix(A);
        Console.WriteLine("Транспонированная матрица A:");
        PrintMatrix(Transpose(A));
        
        if (B != null)
        {
            Console.WriteLine("Матрица B:");
            PrintMatrix(B);
            Console.WriteLine("Транспонированная матрица B:");
            PrintMatrix(Transpose(B));
        }
    }
    
    static int[,] Transpose(int[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        int[,] result = new int[cols, rows];
        
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                result[j, i] = matrix[i, j];
            }
        }
        return result;
    }
    
    // 8. Решение системы уравнений
    static void SolveSystem(int[,] matrix)
    {
        Console.WriteLine("\nРЕШЕНИЕ СИСТЕМЫ УРАВНЕНИЙ");
        Console.WriteLine("Для системы вида AX = B");
        
        if (matrix.GetLength(0) != matrix.GetLength(1))
        {
            Console.WriteLine("ОШИБКА: Матрица коэффициентов должна быть квадратной!");
            return;
        }
        
        int n = matrix.GetLength(0);
        
        // Создаем расширенную матрицу [A|B]
        Console.WriteLine("Введите вектор свободных членов B:");
        double[,] augmented = new double[n, n + 1];
        
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                augmented[i, j] = matrix[i, j];
            }
            Console.Write($"B[{i}] = ");
            augmented[i, n] = double.Parse(Console.ReadLine());
        }
        
        try
        {
            double[] solution = SolveGaussian(augmented, n);
            Console.WriteLine("Решение системы:");
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"x[{i}] = {solution[i]:F4}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ОШИБКА: {ex.Message}");
        }
    }
    
    static double[] SolveGaussian(double[,] augmented, int n)
    {
        // Прямой ход метода Гаусса
        for (int i = 0; i < n; i++)
        {
            // Поиск главного элемента
            int maxRow = i;
            for (int k = i + 1; k < n; k++)
            {
                if (Math.Abs(augmented[k, i]) > Math.Abs(augmented[maxRow, i]))
                    maxRow = k;
            }
            
            if (Math.Abs(augmented[maxRow, i]) < 1e-10)
                throw new Exception("Система не имеет единственного решения!");
            
            // Перестановка строк
            if (maxRow != i)
            {
                for (int k = 0; k <= n; k++)
                {
                    double temp = augmented[i, k];
                    augmented[i, k] = augmented[maxRow, k];
                    augmented[maxRow, k] = temp;
                }
            }
            
            // Обнуление элементов
            for (int k = i + 1; k < n; k++)
            {
                double factor = augmented[k, i] / augmented[i, i];
                for (int j = i; j <= n; j++)
                {
                    augmented[k, j] -= factor * augmented[i, j];
                }
            }
        }
        
        // Обратный ход
        double[] solution = new double[n];
        for (int i = n - 1; i >= 0; i--)
        {
            solution[i] = augmented[i, n];
            for (int j = i + 1; j < n; j++)
            {
                solution[i] -= augmented[i, j] * solution[j];
            }
            solution[i] /= augmented[i, i];
        }
        
        return solution;
    }
    
    // 9. Показать матрицы
    static void ShowMatrices(int[,] A, int[,] B)
    {
        Console.WriteLine("\nТЕКУЩИЕ МАТРИЦЫ");
        
        if (A != null)
        {
            Console.WriteLine("Матрица A:");
            PrintMatrix(A);
        }
        else
        {
            Console.WriteLine("Матрица A: не создана");
        }
        
        if (B != null)
        {
            Console.WriteLine("Матрица B:");
            PrintMatrix(B);
        }
        else
        {
            Console.WriteLine("Матрица B: не создана");
        }
    }
    
    // Вспомогательные методы для вывода
    static void PrintMatrix(int[,] matrix)
    {
        if (matrix == null)
        {
            Console.WriteLine("Матрица не существует");
            return;
        }
        
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{matrix[i, j],8}");
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }
    
    static void PrintDoubleMatrix(double[,] matrix)
    {
        if (matrix == null)
        {
            Console.WriteLine("Матрица не существует");
            return;
        }
        
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{matrix[i, j],10:F4}");
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }
}