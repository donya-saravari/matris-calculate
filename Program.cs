namespace matris_calculate
{
    internal class Program
    {
        public static void FillMatris(int[,] matris)
        {
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    Console.WriteLine($"Please enter number{i+1},{j+1}");
                    matris[i, j] = int.Parse(Console.ReadLine());
                }

            }
        }
        public static void CalculateSum(int[,] matris1, int[,] matris2, int[,] resultMatris)
        {
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    resultMatris[i, j] = matris1[i, j] + matris2[i, j];
                }

            }
            
        }
        public static void CalculateMultiply(int[,] matris1, int[,] matris2, int[,] resultMatris)
        {
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    resultMatris[i, j] = matris1[i, 0] * matris2[0, j] + matris1[i, 1] * matris2[1, j];
                }

            }
        }
        public static void ShowResult(int[,] matris1, int[,] matris2)
        {
            Console.WriteLine("Your sum result is here:");
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    Console.WriteLine($"{i+1},{j+1}:"+ matris1[i,j]);
                }

            }
            Console.WriteLine("Your multiply result is here:");
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    Console.WriteLine($"{i + 1},{j + 1}:" + matris2[i, j]);
                }

            }
        }
        static void Main(string[] args)
        {
            int[,] matris1 = new int[2,2];
            int[,] matris2 = new int[2, 2];
            int[,] multiply = new int[2, 2];
            int[,] sum = new int[2, 2];
            Console.WriteLine("enter first array numbers");
            FillMatris(matris1);
            Console.WriteLine("enter second array numbers");
            FillMatris(matris2);
            CalculateSum(matris1, matris2, sum);
            CalculateMultiply(matris1, matris2, multiply);
            ShowResult(sum, multiply);

        }
    }
}
