using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace BasicIO
{
    class MainApp
    {                
        static void Main(string[] args)
        {            
            long someValue = 0x123456789ABCDEF0;
            Console.WriteLine("[Write]");
            Console.WriteLine($"Orginal Data: 0x{someValue:X16}\nDecimal: {someValue,-1}");

            Stream outStream = new FileStream("a.dat", FileMode.Create);
            byte[] wBytes = BitConverter.GetBytes(someValue);

            Console.Write("Byte array: ");

            foreach (byte b in wBytes)
            {
                Console.Write($"{b:X2} ");
            }
            Console.WriteLine();

            outStream.Write(wBytes, 0, wBytes.Length);
            outStream.Close();

            Stream inStream = new FileStream("a.dat", FileMode.Open);
            byte[] rBytes = new byte[8];

            int i = 0;
            while (inStream.Position < inStream.Length) // Stream.Position은 데이터 idx 나타냄
            {
                rBytes[i++] = (byte)inStream.ReadByte();
            }

            long readValue = BitConverter.ToInt64(rBytes, 0);
            Console.WriteLine("\n[Read]");
            Console.WriteLine($"Orginal Data: 0x{readValue:X16}\nRead Value: {readValue}");
            inStream.Close();

            /*
            Stream stream1 = new FileStream("a.dat", FileMode.Create); // 파일 생성
            Stream stream2 = new FileStream("b.DAT", FileMode.Open); // 파일 열기
            Stream stream3 = new FileStream("c.dat", FileMode.OpenOrCreate); // 파일 열거나 없으면 생성            
            Stream stream4 = new FileStream("d.dat", FileMode.Truncate); // 파일을 비워서 열기
            Stream stream5 = new FileStream("e.dat", FileMode.Append); // 덧붙이기 모드로 열기
            */

            /*
            // FileStream Write obj 생성
            Stream outStream = new FileStream("a.dat", FileMode.Create);

            byte[] wBytes = BitConverter.GetBytes(someValue);
            outStream.Write(wBytes, 0, wBytes.Length);
            outStream.Close();

            byte[] rBytes = new byte[8];

            // FileStream Read obj 생성
            Stream inStream = new FileStream("a.dat", FileMode.Open);
            inStream.Read(rBytes, 0, rBytes.Length);
            */
        }
    }
}
