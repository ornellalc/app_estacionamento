using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace estacionamento.objeto
{

    
    
        public class carro
        {
            public int id;
            public string nome;
            public string modelo;
            public string cor;
            public string placa;

            // Método para cadastrar o carro
            public bool cadastrar(conexao conexao)
            {
                bool resultado = false;
                string sql = "INSERT INTO carro (nome, modelo, cor, servico) VALUES (@nome, @modelo, @cor, @servico)";
                string[] campos = { "@nome", "@modelo", "@cor", "@servico" };
                object[] valores = { nome, modelo, cor, placa };

                if (conexao.cadastrar(campos, valores, sql) >= 1)
                {
                    resultado = true;
                }
                return resultado;
            }


        }



}
