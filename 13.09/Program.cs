using System;

class Program
{
    // 1
    static double AveragePositive(double[] arr)
    {
        double sum = 0;
        int count = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] > 0)
            {
                sum += arr[i];
                count++;
            }
        }
        return count > 0 ? sum / count : 0; // если нет положительных — возвращаем 0
    }

    // 2  
    static void ReverseArray(double[] arr)
    {
        for (int i = 0; i < arr.Length / 2; i++)
        {
            double temp = arr[i];
            arr[i] = arr[arr.Length - 1 - i];
            arr[arr.Length - 1 - i] = temp;
        }
    }

    // 3
    static void PrefixSum(double[] arr)
    {
        for (int i = 1; i < arr.Length; i++)
        {
            arr[i] = arr[i] + arr[i - 1];
        }
    }

    // 4
    static void ShiftRight(int[] arr)
    {
        if (arr.Length == 0) return;
        int last = arr[arr.Length - 1];
        for (int i = arr.Length - 1; i > 0; i--)
        {
            arr[i] = arr[i - 1];
        }
        arr[0] = last;
    }

    // 5
    static int CountDistinct(int[] arr)
    {
        int count = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            bool isUnique = true;
            for (int j = 0; j < i; j++)
            {
                if (arr[i] == arr[j])
                {
                    isUnique = false;
                    break;
                }
            }
            if (isUnique) count++;
        }
        return count;
    }

    static void Main()
    {
        double[] realNumbers = { -3.5, 2.1, 4.3, 0, -1.2 };
        Console.WriteLine("Среднее положительных: " + AveragePositive(realNumbers));

        ReverseArray(realNumbers);
        Console.WriteLine("Перевернутый массив: " + string.Join(", ", realNumbers));

        PrefixSum(realNumbers);
        Console.WriteLine("Массив с накопленной суммой: " + string.Join(", ", realNumbers));

        int[] intNumbers = { 1, 2, 3, 4, 2, 3 };
        ShiftRight(intNumbers);
        Console.WriteLine("Сдвиг вправо: " + string.Join(", ", intNumbers));

        Console.WriteLine("Количество различных значений: " + CountDistinct(intNumbers));
    }
}
