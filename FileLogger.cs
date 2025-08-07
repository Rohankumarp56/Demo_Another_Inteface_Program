using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Demo_Another_Inteface_Program
{
    public class FileLogger : IFileLogger
    {
        private readonly string _filePath = "log.txt";
        public void LOGtoFILE(string message)
        {
            File.AppendAllText(_filePath, $"File Log: {message}\n");
            Console.WriteLine($"Logged to file:");
        }

        public void ReadLog()
        {
            if (File.Exists(_filePath))
            {
                string logContent = File.ReadAllText(_filePath);
                Console.WriteLine("Reading file:");
                Console.WriteLine(logContent);
            }
            else
            {
                Console.WriteLine("Log file does not exist.");
            }
        }
    }

    public class DatabaseLogger : IDatabaseLogger
    {
        public void LOGtoDatabase(string message)
        {
            // Simulate logging to a database
            Console.WriteLine($"Database Log: {message}");
        }
    }
}
