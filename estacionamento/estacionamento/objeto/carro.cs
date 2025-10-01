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
            public string servico;
        bool cadastrar()
        {
            conexao conexao = new conexao();

            bool resultado = false;
            string sql = "insert into financeiro (nome, modelo, cor, servico)" +
                 " values(@nome, @modelo, @cor, @servico)";
            string[] campos = { "@nome", "@modelo", "@cor", "@servico" };
            object[] valores = { nome, modelo, cor, servico };



            if (conexao.cadastrar(campos, valores, sql) >= 1)
            {
                resultado = true;
            }
            return resultado;


        }


    }
}
