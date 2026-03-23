using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_Task.Models;
public class Doctor : Person
{
    public string Specialty { get; set; }

    public override void DisplayInfo()
    {
        Console.WriteLine("Doctor Info:");
        Console.WriteLine($"Name:{GetFullName()} | Specialty:{Specialty} | Phone: {Phone}");
    }

}
