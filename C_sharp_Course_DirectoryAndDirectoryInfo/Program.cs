using System.IO;

namespace C_sharp_Course_DirectoryAndDirectoryInfo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Directory.CreateDirectory(@"C:\source\deneme");

            //var files = Directory.GetFiles(@"C:/source/repos/C_sharp_course_Arrays_and_Lists_ex1",  "*.*", SearchOption.AllDirectories);
            //foreach(var file in files)
            //    Console.WriteLine(file);

            var directories = Directory.GetDirectories(@"C:\source\repos", "*.*", SearchOption.AllDirectories);
            foreach (var d in directories)
                Console.WriteLine(d);

            Directory.Exists("...");

            var directoryInfo = new DirectoryInfo("...");
            directoryInfo.GetFiles();
            directoryInfo.GetDirectories();

            

        }
    }
}
