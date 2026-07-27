using System;

namespace KeyBotDiscord.Models
{
    public class LicenseKey
    {
        public string Key { get; set; }

        public bool Usada { get; set; }

        public string Usuario { get; set; }

        public DateTime DataCriacao { get; set; }

        public DateTime DataExpiracao { get; set; }
    }
}