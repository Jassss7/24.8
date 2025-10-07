using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _24._8
{
    public class Amico
    {
     
            public string Nome { get; set; }
            public string Cognome { get; set; }
            public string Indirizzo { get; set; }
            public string Email { get; set; }
            public string Numero { get; set; }
            public StatoCivile Stato { get; set; }  

            public Amico(string nome, string cognome, string indirizzo, string email, string numero, StatoCivile stato)
            {
                Nome = nome;
                Cognome = cognome;
                Indirizzo = indirizzo;
                Email = email;
                Numero = numero;
                Stato = stato;
            }

            public override string ToString()
            {
                return $"Nome: {Nome}, Cognome: {Cognome}, Indirizzo: {Indirizzo}, Email: {Email}, Numero: {Numero}, stato civile: {Stato}";
            }
        }

    }
public enum StatoCivile
{
    Sposato,
    NonSposato
}

