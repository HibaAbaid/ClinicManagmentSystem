namespace ClinicManagement.Models;

public class Patient
{
    public int    Id     { get; set; }
    public string Name   { get; set; } = "";
    public int    Age    { get; set; }
    public string Gender { get; set; } = "";
}

public class Doctor
{
    public int    Id             { get; set; }
    public string Name           { get; set; } = "";
    public string Specialization { get; set; } = "";
    public string Gender         { get; set; } = "";
}

public class Appointment
{
    public int      Id              { get; set; }
    public int      PatientId       { get; set; }
    public int      DoctorId        { get; set; }
    public DateTime AppointmentDate { get; set; }
    public string   PatientName     { get; set; } = "";
    public string   DoctorName      { get; set; } = "";
}

public class Medicine
{
    public int    Id   { get; set; }
    public string Name { get; set; } = "";
}

public class Bill
{
    public int      Id              { get; set; }
    public int      PatientId       { get; set; }
    public int      MedicineId      { get; set; }
    public decimal  PaidAmount      { get; set; }
    public decimal  TotalBillAmount { get; set; }
    public DateTime BillDate        { get; set; }
    public string   PatientName     { get; set; } = "";
    public string   MedicineName    { get; set; } = "";
}

public class Prescription
{
    public int      Id           { get; set; }
    public int      PatientId    { get; set; }
    public int      DoctorId     { get; set; }
    public int      MedicineId   { get; set; }
    public string   Dose         { get; set; } = "";
    public string   Frequency    { get; set; } = "";
    public string   Duration     { get; set; } = "";
    public DateTime PrescDate    { get; set; }
    public string   PatientName  { get; set; } = "";
    public string   DoctorName   { get; set; } = "";
    public string   MedicineName { get; set; } = "";
}

public class AppUser
{
    public int    Id       { get; set; }
    public string Username { get; set; } = "";
    public string Role     { get; set; } = "Staff";
}
