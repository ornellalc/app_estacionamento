using estacionamento.objeto;
using Org.BouncyCastle.Asn1.Cmp;

namespace estacionamento
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Preencher o ComboBox com os status disponíveis
            cmbstatus.Items.Add("Ocupada");
            cmbstatus.Items.Add("Livre");

            // Define o item padrão (opcional)
            cmbstatus.SelectedIndex = 0;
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

            string status = cmbstatus.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(status))
            {
                MessageBox.Show("Selecione o status da vaga (Ocupada ou Livre).");
                return;
            }

            try
            {
                // Cadastrar o carro
                carro c = new carro();
                c.placa = txtplaca.Text;
                c.modelo = txtmodelo.Text;
                c.cor = txtcor.Text;


                if (!c.cadastrar(con))
                {
                    MessageBox.Show("Erro ao cadastrar carro.");
                    return;
                }

                // Cadastrar a vaga
                vaga v = new vaga();
                v.numero = int.Parse(txtid.Text);
                v.status = status;
                v.horario = dateTimePicker1.Value;

                if (!v.cadastrar(con))
                {
                    MessageBox.Show("Erro ao registrar vaga.");
                    return;
                }

                MessageBox.Show("Carro e vaga cadastrados com sucesso!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtid.Text = row.Cells["numero"].Value.ToString(); // Número da vaga
                cmbstatus.Text = row.Cells["status"].Value.ToString(); // Status da vaga
                dateTimePicker1.Value = Convert.ToDateTime(row.Cells["horario"].Value); // Horário
            }
        }
    }
}
