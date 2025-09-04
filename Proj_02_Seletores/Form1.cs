namespace _02_Seletores
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        //RadioButton
        private void btnEnviar_Click(object sender, EventArgs e)
        {
            string resposta = "";
            if (rdoA.Checked)
            {
                resposta = "Resposta errada, tente novamente";
                lblResposta.ForeColor = Color.Crimson;
            }
            else if (rdoB.Checked)
            {
                resposta = "Resposta errada, tente novamente";
                lblResposta.ForeColor = Color.Crimson;
            }
            else if (rdoC.Checked)
            {
                resposta = "Resposta errada, tente novamente";
                lblResposta.ForeColor = Color.Crimson;
            }
            else if (rdoD.Checked)
            {
                resposta = "Resposta correta";
                lblResposta.ForeColor = Color.Green;
            }

            lblResposta.Text = resposta;
            lblResposta.Visible = true;
        }


        //CheckBox
        private void btnAnime_Click(object sender, EventArgs e)
        {
            List<string> listaAnimes = new List<string> { };
            if (chk1.Checked) listaAnimes.Add(chk1.Text);
            if (chk2.Checked) listaAnimes.Add(chk2.Text);
            if (chk3.Checked) listaAnimes.Add(chk3.Text);
            if (chk4.Checked) listaAnimes.Add(chk4.Text);
            if (chk5.Checked) listaAnimes.Add(chk5.Text);
            if (chk6.Checked) listaAnimes.Add(chk6.Text);
            if (chk7.Checked) listaAnimes.Add(chk7.Text);
            if (chk8.Checked) listaAnimes.Add(chk8.Text);

            string resposta = string.Join(",", listaAnimes);

            lblAnimes.Text = resposta;
            lblAnimes.Visible = true;
        }

        //ComboBox

        private void btnVerificar_Click(object sender, EventArgs e)
        {
            string time = cmbTimes.SelectedItem.ToString();

            lblPrintTime.Text = $"O melhor time é {time}";
            
        }
    }
}
