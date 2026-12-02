using System.ComponentModel.DataAnnotations;

namespace App.Models;

public class Ksiazka
{
    public int Id {get; set;}

    [Required(ErrorMessage = "Podaj tytuł")]
    public string Tytul {get; set;} = "";

    [Range(1, 2026, ErrorMessage = "Podaj poprawny rok wydania")]
    public int RokWydania {get; set;}

    [Range(1, int.MaxValue, ErrorMessage = "Podaj liczbę stron")]
    public int LiczbaStron {get; set;}

    [Required(ErrorMessage = "Podaj gatunek")]
    public string Gatunek {get; set;} = "";

    [Required(ErrorMessage = "Podaj język")]
    public string Jezyk {get; set;} = "";

    [Range(1, int.MaxValue, ErrorMessage = "Wybierz autora")]
    public int AutorId {get; set;}
    
    public Autor? Autor {get; set;} 
}
