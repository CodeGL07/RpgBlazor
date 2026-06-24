using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RpgBlazor.Models.Enuns; // Adicionado para o enumeration

namespace RpgBlazor.Models
{
    public class PersonagemViewModel
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int Forca { get; set; }
        public int PontosVida { get; set; }
        public int Defesa { get; set; }
        public int Inteligencia { get; set; }
        public int Classe { get; set; }
        public byte[]? FotoPersonagem { get; set; }
        public int Disputas { get; set; }
        public int Vitorias { get; set; }
        public int Derrotas { get; set; }

    }
}