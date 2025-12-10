namespace LeetCode_2469
    {
        internal class Program
        {
            static void Main(string[] args)
            {
                Console.Write("輸入攝氏溫度");
                int c = Console.Read();

                Console.Write("當攝氏溫度為" + c + "度時\n");
                Console.Write("K氏溫度Kelvin = " + ConvertTemperature(c)[0] + "\n" + "華氏溫度Fahrenheit = " + ConvertTemperature(c)[1]);
                Console.Read();

                //LeetCode 2469
                // 函式 1.回傳值 double[], 2.輸入參數 double celsius
                double[] ConvertTemperature(double celsius)
                {

                    //1. 輸入
                    //double celsius //攝氏
                    double Kelvin; //K式
                    double Fahrenheit; //華式

                    //2. 處理
                    Kelvin = celsius + 273.15;
                    Fahrenheit = celsius * 1.80 + 32.00;

                    //3.輸出
                    //return [Kelvin , Fahrenheit];
                    double[] result = new double[3];

                    result[0] = Kelvin;
                    result[1] = Fahrenheit;

                    return result;
                }

            }
        }
    }
