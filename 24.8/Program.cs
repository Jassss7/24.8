// See https://aka.ms/new-console-template for more information
using _24._8;
using static System.Runtime.InteropServices.JavaScript.JSType;

Console.WriteLine("inserisci dato amico in formato:nome,cognome,indirizzo,email,Tel.,statocivile");
string dato = Console.ReadLine();
string[] dati = dato.Split(',');
StatoCivile stato = Enum.Parse<StatoCivile>(dati[5]);
Amico amico = new(dati[0], dati[1], dati[2], dati[3], dati[4], stato);
Console.WriteLine(amico);


