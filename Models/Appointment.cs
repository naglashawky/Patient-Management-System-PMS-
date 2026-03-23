using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using oop_Task.Enums;

namespace oop_Task.Models;
public class Appointment
{
    public int id { get; set; }
    public Doctor Doctor { get; set; }
    public Patient Patient { get; set; }
    public DateTime Date { get; set; }
    public AppointmentStatus Status { get; set; }
}
