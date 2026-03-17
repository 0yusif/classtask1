using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace classtask1.models
{
    internal class Student : Person
    {
        private int _grade;
        public int Grade

        {


            get
            {
                return _grade;
            }

            set
            {
                if (_grade != 0)
                {
                    _grade = value;
                }
            }


        }
        public void Study()
        {
            Console.WriteLine("Telebe oxuyur");
        }

    }

}
