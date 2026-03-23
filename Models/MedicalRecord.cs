using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using oop_Task.Enums;
namespace oop_Task.Models;
public class MedicalRecord
{
    public int id { get; set; }
    public Patient Patient { get; set; }
    public string Diagnosis { get; set; }
    public string Prescription { get; set; }
    public string Notes { get; set; }
    public DateTime VisitDate { get; set; }
}
