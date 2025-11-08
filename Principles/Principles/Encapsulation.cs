using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principles
{
    public class Encapsulation
    {
        private string Username;
        public string Status = "Developers";
        
        public void setName(string abc)
        {
            Username = abc;
            Console.WriteLine(Status);
            Console.WriteLine(Username);
        }

         //public string getName()
        //{
        //    return Username;
        //}


    }
}
