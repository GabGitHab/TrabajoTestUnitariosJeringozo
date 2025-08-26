using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoJeringozo
{
    public class Jeringozo
    {
        public string Encriptar(string texto)
        {
            string[] vocales = { "a", "e", "i", "o", "u" };
            string textoEncriptado = "";

            for (int i = 0; i < texto.Length; i++)
            {
                string letra = texto[i].ToString();
                textoEncriptado += letra;
                for (int j = 0; j < vocales.Length; j++)
                {
                    if (letra == vocales[j])
                    {
                        textoEncriptado = textoEncriptado + "p" + letra;
                    }
                }
            }
            return textoEncriptado;
        }


        public string Desencriptar(string textoEncriptado)
        {
            string[] vocales = { "a", "e", "i", "o", "u" };
            string textoDesencriptado = "";

            for (int i = 0; i < textoEncriptado.Length; i++)
            {
                string letra = textoEncriptado[i].ToString();
                textoDesencriptado = textoDesencriptado + letra;

                for (int j = 0; j < vocales.Length; j++)
                {
                    if (letra == vocales[j] && i + 2 < textoEncriptado.Length)
                    {
                        if (textoEncriptado[i + 1] == 'p' && textoEncriptado[i + 2].ToString() == letra)
                        {
                            i += 2;
                        }
                    }
                }
            }
            return textoDesencriptado;
        }
    }

}
