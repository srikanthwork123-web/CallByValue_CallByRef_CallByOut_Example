using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CallByValue_CallByRef_CallByOut_Example
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*       
Function or method both are same.in c# we pronuce/speak   method and in javascript we pronuce/speak function.
Passing parameter mechanism:-(we are passing parameters to metho. to perform some opertions in method inside.
============================
Passing a value to a Method is called as passing parameter mechanism.
  Q) Why we have to pass a value to the function?
A) According to the requirement if that function/method is required some values for
functionality, to invoke that function we have to pass some value.    
   Q) How to pass a value to the function?
A) To pass a value to the function we are taking the help of parameters. 
 ///**********************************           
Parameters are classified into two types
1) Actual parameters
2) Formal parameters  
//*******************************************            
            
            */
//Employee.Add(10, 20);//here 10,20 are parmaetervalues. we are passing to the method .we called this one as "parametersvalue"
//This is normal method calling..just explaing the process here
            int x = 10;//here int default value is 0,= is assignment opertor it replace the old value with new value 10 here.
            int y = 20;//Actual parameters: Calling method parameters are actual parameters
Employee.Add(x, y);//x and y are actual parameters.here we are calling the Add()method with the help of classname.methodname
//*************************************************************
/*
//1.Call by value example(modified values will not reflect back here from the method)
=================================
1) Call by value:(by default mechaninsm of method passing is call by value)
=> In call by value when formal parameters are modified, the modifications will
not be reflected back to actual parameter.
=> In call by value while passing the parameter we will pass actual value
*/
Employee obj=new Employee();
        int z = 1000;//we will pass actual value
        obj.payfee(z);//z is actual parameter
    Console.WriteLine("z value is :" + z);
            //In call by value whever values we are passing to the method ,that changes will not reflect back here.
            //*******************************************************
            /*   
            2) Call by reference:(modified values will  reflect back here from the method)
                            ==========================
            =>In call by reference when formal parameters are modified the modifications
                        will be reflecting back to actual parameters.
            => In call by reference while passing the parameters and while catching the
                        parameters  we should use “Ref” keyword
            => Ref parameter should be initialized with some value otherwise compiler will
                        generate an error.

                        */
            //value is intilization for Ref keyword is  a mandatory.
            int a = 1000;//For ref must be assiging the value ,other wise ref keyword throws compile time error.
            obj.payfee(ref a);//passing the parameters to the method time we should use ref keyword.
            Console.WriteLine("a value is :" + a);
            
            //In call by refrence whever values we are passing to the method ,that changes will not reflect back here.
            //*******************************************************************************
            /*
            3)Call by out:-(modified values will  reflect back here from the method)
            ====================
            =>In call by out when formal parameters are modified those modifications will be
            reflected back to actual parameters it is almost all same as call by reference.
            =>In call by out while passing the parameters and while catching the parameters we
            have to use out keyword.
            =>Out parameter is not required to initialize with any value if we initialize also CLR
            will ignores that value.
            =>In call by out also while passing the parameters we are passing the address of the
            parameter.
            */




            Student studentObj = new Student();
            int s;//value is intilization for out keyword is not a mandatory.
            studentObj.payfee(out s);
            Console.WriteLine("s value is :" + s);
            //Note:Void method also return the data with the help of ref and out keywords
            //For ref keyword we must pass the intial value
            //For out keyword no need to pass the intial value.

            //============we can use ref,out,normal parameters in one method also.
            int totalfee;
            int busPrice = 900;
            studentObj.payfee(out totalfee,ref busPrice,1000);
            Console.WriteLine("totalfee value is :" + totalfee);
            Console.WriteLine("totalfee value is :" + busPrice);

            Console.ReadLine();//write in ending of the program 
        }
    }
}
