using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace estacionamento.objeto
{
    
        public class vaga
        {
            public int id;
            public int numero;
            public string status;
            public DateTime horario;

            public bool cadastrar(conexao conexao)
            {
                bool resultado = false;
                string sql = "INSERT INTO vaga (numero, status, horario) VALUES (@numero, @status, @horario)";
                string[] campos = { "@numero", "@status", "@horario" };
                object[] valores = { numero, status, horario };

                if (conexao.cadastrar(campos, valores, sql) >= 1)
                {
                    resultado = true;
                }
                return resultado;
            }
        }
    }









