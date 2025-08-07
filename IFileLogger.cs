using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Another_Inteface_Program
{
    internal interface IFileLogger
    {
        
            void LOGtoFILE(string message);
        
       
    }
    public interface IDatabaseLogger
    {
        void LOGtoDatabase(string message);
    }
}
