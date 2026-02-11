using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallByValue_CallByRef_CallByOut_Example
{
    internal class Student
    {
        public void payfee(out int totfee)
        {
            int adminfee = 1200;//this is one int variable and assiging the data here
            int semfee = 1400;//this is one int variable and assiging the data here
            totfee = adminfee + semfee;
            Console.WriteLine("total fee is :" + totfee);
        }

        public void payfee(out int totfee,ref int busPrice,int totaldistancekilometers)//here  totfee is outparameter,busprice is  ref parameter.
        {
            int adminfee = 1200;//this is one int variable and assiging the data here
            int semfee = 1400;//this is one int variable and assiging the data here
            totfee = adminfee + semfee;
            busPrice = totaldistancekilometers * 3;

            Console.WriteLine("total fee is :" + totfee);
            Console.WriteLine("total fee is :" + busPrice);
        }
    }
}
