using System.ComponentModel.DataAnnotations;

namespace Oblig1.Models;

public class Loan
{
    public int Id { get; set; }
    [DataType(DataType.Date)]
    public DateTime LoanDate { get; set; }
    public int DeviceId { get; set; }
    public Device? Device { get; set; }
    public int StudentId { get; set; }
    public Student? Student { get; set; }
}
