using KeyBotDiscord.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace KeyBotDiscord.Services
{
    public class KeyService
    {
        private readonly string arquivo;
        private readonly string arquivoPainel;

        private List<LicenseKey> keys;

        public KeyService()
        {
            // keys.json do BOT
            arquivo = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "keys.json"
            );

            // keys.json do PAINEL
            arquivoPainel = @"C:\Users\Admin\Desktop\KN CHEATS\BASIC EXTERNAL\bin\Debug\keys.json";

            CarregarKeys();
        }


        private void CarregarKeys()
        {
            if (File.Exists(arquivo))
            {
                try
                {
                    string criptografado = File.ReadAllText(arquivo);

                    string json = CryptoService.Descriptografar(criptografado);

                    keys = JsonSerializer.Deserialize<List<LicenseKey>>(json)
                           ?? new List<LicenseKey>();
                }
                catch
                {
                    keys = new List<LicenseKey>();
                }
            }
            else
            {
                keys = new List<LicenseKey>();
                SalvarKeys();
            }
        }


        private void SalvarKeys()
        {
            string json = JsonSerializer.Serialize(keys, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            string criptografado = CryptoService.Criptografar(json);

            File.WriteAllText(arquivo, criptografado);
        }


        private void SalvarKeysPainel()
        {
            string json = JsonSerializer.Serialize(keys, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            string criptografado = CryptoService.Criptografar(json);

            File.WriteAllText(arquivoPainel, criptografado);
        }


        public string GerarKey(int dias)
        {
            string novaKey =
                "KN-" +
                Guid.NewGuid()
                .ToString()
                .Substring(0, 8)
                .ToUpper();

            keys.Add(new LicenseKey
            {
                Key = novaKey,
                Usada = false,
                Usuario = "",
                DataCriacao = DateTime.Now,
                DataExpiracao = DateTime.Now.AddDays(dias)
            });

            // Salva o keys.json do BOT
            SalvarKeys();

            // Salva o keys.json do PAINEL
            SalvarKeysPainel();

            return novaKey;
        }
    }
}