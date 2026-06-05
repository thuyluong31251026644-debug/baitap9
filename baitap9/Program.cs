using System.Xml;

internal class Program
{
    
    static void Main()
    {
       Console.OutputEncoding = System.Text.Encoding.UTF8;
        string path= " dayso.txt";
        int n=10;
        GhiDaySo (path, n);
        DocDaySo(path);
        Console.WriteLine("Đã ghi file thành công");
    }
    //1: Ghi và đọc dãy số nguyên
    static void GhiDaySo(string path, int n)
    {
        Random dayso= new Random();
        using (StreamWriter sw= new StreamWriter(path))
        {
            for(int i=0; i<n; i++)
            {
                sw.WriteLine(dayso.Next(1,101));
            }
        }
    }
    static void DocDaySo(string path)
    {
        if (!File.Exists(path))
        {
            Console.WriteLine("file không tồn tại");
            return;
        }
        string[] lines= File.ReadAllLines(path);
        for (int i=0; i<lines.Length; i++)
        {
            Console.Write(lines[i]);
            if (i<lines.Length - 1)
            {
                               Console.Write(", ");
            }    
        }
        Console.WriteLine();
    }
}