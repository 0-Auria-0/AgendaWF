using System.Data;

namespace AgendaWF
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //DAAgenda.path = "Novo caminho para o banco de dados";
            DALAgenda.CriarBancoSQlite();
            DALAgenda.CriarTabelaSQlite();
            ExibirDados();
        }
        private void ExibirDados()
        {
            try
            {
                DataTable dt = new DataTable();
                dt = DALAgenda.GetContatos();
                dgvDados.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao exibir os dados: " + ex.Message);
            }
        }

        private void btInserir_Click(object sender, EventArgs e)
        {
            try
            {
                Contato contato = new Contato();
                contato.Id = Convert.ToInt32(textID.Text);
                contato.Nome = textNOME.Text;
                contato.Email = textEMAIL.Text;
                DALAgenda.Add(contato);
                ExibirDados();
                textID.Clear();
                textNOME.Clear();
                textEMAIL.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao exibir os dados: " + ex.Message);
            }
        }
        private void btAlterar_Click(object sender, EventArgs e)
        {
            try
            {
                Contato contato = new Contato();
                contato.Id = Convert.ToInt32(textID.Text);
                contato.Nome = textNOME.Text;
                contato.Email = textEMAIL.Text;
                DALAgenda.Update(contato);
                ExibirDados();
                textID.Clear();
                textNOME.Clear();
                textEMAIL.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar os dados: " + ex.Message);
            }
        }
        private void btExcluir_Click(object sender, EventArgs e)
        {
            try
            {

                int id = Convert.ToInt32(textID.Text);
                DALAgenda.Delete(id);
                ExibirDados();
                textID.Clear();
                textNOME.Clear();
                textEMAIL.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao excluir os dados: " + ex.Message);
            }
        }
        private void btLocalizar_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = new DataTable();
                if (textID.Text != "")
                {
                    int id = Convert.ToInt32(textID.Text);
                    dt = DALAgenda.GetContato(id);
                }
                else
                {
                    string nome = textNOME.Text;
                    dt = DALAgenda.GetContatos(nome);
                }
                dgvDados.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao localizar os dados: " + ex.Message);
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }


    }
}