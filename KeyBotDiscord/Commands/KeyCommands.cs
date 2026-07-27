using Discord.WebSocket;
using KeyBotDiscord.Services;
using System;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;

namespace KeyBotDiscord.Commands
{
    public class KeyCommands
    {
        private readonly KeyService keyService;

        public KeyCommands()
        {
            keyService = new KeyService();
        }


        public async Task HandleMessage(SocketMessage message)
        {
            if (message.Content == "!gerarkey1")
            {
                string key = keyService.GerarKey(1);

                await EnviarKeyJson(message, key, "1 dia");
            }


            if (message.Content == "!gerarkey7")
            {
                string key = keyService.GerarKey(7);

                await EnviarKeyJson(message, key, "7 dias");
            }


            if (message.Content == "!gerarkey30")
            {
                string key = keyService.GerarKey(30);

                await EnviarKeyJson(message, key, "30 dias");
            }
        }


        private async Task EnviarKeyJson(SocketMessage message, string key, string duracao)
        {
            await message.Channel.SendMessageAsync(
                $"KEY de {duracao}:\n`{key}`"
            );

            await message.Channel.SendMessageAsync(
               $"https://www.mediafire.com/file/mrnhrmzmtgbrueg/PAINEL_KN.zip/file"
           );


            string arquivoKeys = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "keys.json"
            );


            string pastaTemp = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "TempKey"
            );


            string zip = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "KEY.zip"
            );


            try
            {
                if (!File.Exists(arquivoKeys))
                {
                    await message.Channel.SendMessageAsync(
                        "keys.json não encontrado!"
                    );

                    return;
                }


                if (Directory.Exists(pastaTemp))
                {
                    Directory.Delete(pastaTemp, true);
                }


                Directory.CreateDirectory(pastaTemp);


                // Copia o keys.json criptografado
                File.Copy(
                    arquivoKeys,
                    Path.Combine(pastaTemp, "keys.json")
                );


                // PEGA UM ARQUIVO QUE JÁ EXISTE E COLOCA NO ZIP
                string arquivoExistente = @"C:\Users\Admin\Desktop\DLL ESP.zip";


                if (File.Exists(arquivoExistente))
                {
                    File.Copy(
                        arquivoExistente,
                        Path.Combine(
                            pastaTemp,
                            Path.GetFileName(arquivoExistente)
                        )
                    );
                }


                if (File.Exists(zip))
                {
                    File.Delete(zip);
                }


                ZipFile.CreateFromDirectory(
                    pastaTemp,
                    zip
                );


                await message.Channel.SendFileAsync(
                    zip,
                    "KEY.zip"
                );


                Directory.Delete(
                    pastaTemp,
                    true
                );
            }
            catch (Exception ex)
            {
                await message.Channel.SendMessageAsync(
                    "Erro ao criar KEY.zip: " + ex.Message
                );
            }
        }
    }
}