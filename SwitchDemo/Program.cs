using System;
using static System.Console;

class DivisionBasedOnMajor
{
    enum Major
    {
        ACCOUNTING =1, CIT, ENGLISH,MATH, MARKETING
    }

   enum States
    {
        NORMAL = 0, HUNGRY = 1, BORED = 2, SLEEPY =4, SNEEZY=8
    }
    static void Main()

    {
        int major;
        string message;
        Write("ENter your major code");
        major = Convert.ToInt32(ReadLine());
        switch ((Major)major)
        {
            case Major.ACCOUNTING:
            case Major.MARKETING:
                message = "School of Business";
                break;
                    default:
                message = "Unknown Major";
                break;
            case Major.CIT:
            case Major.MATH:
                message = "School of Media and Information Technology";
                break;

        }

        WriteLine("You secified {0}", message);
    }

    }
                
