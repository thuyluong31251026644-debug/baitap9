using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baitap9
{
    internal class bai2
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            string srcPath = "nguon.txt";
            string destPath = "dich.txt";
            File.WriteAllLines(srcPath, new string[] { "Hello",
                "World", "C#", " ","", "Programming" });
        }

        static void SaoChepLoaiBoDongTrong(string srcPath, string destPath)
        {
            if (!File.Exists(srcPath))
            {
                Console.WriteLine("Lỗi: File nguồn không tồn tại!");
                return;
            }

            using (StreamReader reader = new StreamReader(srcPath))
            using (StreamWriter writer = new StreamWriter(destPath))
            {
                    string line;

                    // Vòng lặp: Đọc từng dòng từ file nguồn cho đến khi hết file (reader.ReadLine() trả về null)
                    while ((line = reader.ReadLine()) != null)
                {
                    // Kiểm tra xem dòng vừa đọc có KHÔNG phải là dòng trống hay không.
                    // Hàm string.IsNullOrWhiteSpace(line) sẽ trả về true nếu dòng đó:
                    // + Bị rỗng hoàn toàn ("")
                    // + Hoặc chỉ chứa ký tự khoảng trắng ("   ")
                    // Dấu chấm than (!) phía trước nghĩa là phủ định (Nếu KHÔNG TRỐNG)
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        // Nếu dòng hợp lệ (không trống), ghi dòng đó vào file đích
                        writer.WriteLine(line);
                    }
                }
            }
        }
    }
}
