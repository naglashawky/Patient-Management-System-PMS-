using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using oop_Task.Enums;
namespace oop_Task.Models;
public class Patient : Person
{
    public int Age { get; set; }
    public Gender Gender { get; set; }
    public string Address { get; set; }
    public BloodType BloodType { get; set; }
    public override void DisplayInfo()
    {
        Console.WriteLine("Patient Info:");
        Console.WriteLine($"Name:{GetFullName()} | Age:{Age} | Gender: {Gender} | Phone: {Phone} | Address: {Address} ");

    }
}