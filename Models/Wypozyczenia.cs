using System.ComponentModel.DataAnnotations;
using System.Data;

namespace App.Models;

public class Wypozyczenia
{
    public int Id {get; set;}
    public DataSetDateTime Start {get; set;}
    public DataSetDateTime End {get; set;}
}
