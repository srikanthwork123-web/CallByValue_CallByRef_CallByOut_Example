using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallByValue_CallByRef_CallByOut_Example
{
    internal class Employee
    {
        /*
         Q) What is parameter?
         A) A variable which is declared within the method signature can be called as parameter.
         //=============================================================================
         public static void Add(int a,int b)   .........This is called Method Signature.
        //======================================================================================

        {
           //your logic/Functionality written inside curly bracket open {,curly bracket close}...

        }
        this is called Method body.
        //==========================================================================
        *entire method we called as "signature" or method...most of the time we are speaking method

        *if you want to pass any value to the method with the help of parameters we can pass.
        without parameters we can not pass the value to the method.



        */

        public static void Add(int a,int b)//here int a,int b we called as"parameters".we called this is also  formal parameter
        {//Method is used to perform some opertion  and return the data if required.
          //To perform some opertions variables is required.by using varibales we can do some maniplulations like (add,sub,multiplication,divison....etc)
            int result = a + b;//Fuctionality or logic//Add opertion perform here.
            Console.WriteLine(result);
        }



        public void payfee(int a) // a is formal parameter
        {
            a = a + 1500;
            Console.WriteLine("a value is:" + a);
        }


        public void payfee(ref int a)// a is formal parameter
        {
            a = a + 1500;
            Console.WriteLine("a value is:" + a);
        }

       
    }





}

