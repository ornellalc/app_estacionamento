using estacionamento.objeto;

namespace estacionamento
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void txtid_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnconfirmar_Click(object sender, EventArgs e)
        {
            conexao con = new conexao();
            con.getConexao();

            vaga fin = new vaga();
            if(chkentrada.Checked == true)
            {
                fin.status = chkentrada.Text;
            } 
            if(chksaida.Checked == true)
            {
                fin.status = chksaida.Text;
            }

           
            vaga vg = new vaga();
            vg.status = chkentrada.Text;
            vg.horario = dateTimePicker1.Value;
            vg.numero = Convert.ToInt32(txtid.Text);
            if (vg.cadastrar(con) == true)
                fin.horario = dateTimePicker1.Value;
            fin.numero = Convert.ToInt32( txtid.Text);
            if (fin.cadastrar(con) == true )
            {
                MessageBox.Show("CADASTRADO COM SUCESSO!");
            }

        }
    }
}
