using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace TesteTecnicoHmb
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void txtInput_TextChanged(object sender, EventArgs e)
        {
            lblText.Text = "Texto: " + txtInput?.Text;
            int holes = CountHoles(txtInput?.Text ?? string.Empty);
            lblCount.Text = "Quantidade de buracos: " + holes;
            lblAccent.Text = "Texto sem acentos: " + RemoveAccents(txtInput.Text);
        }

        private string RemoveAccents(string texto)
        {
            if (string.IsNullOrEmpty(texto))
            {
                return texto;
            }

            string normalized = texto.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (char c in normalized)
            {
                var uc = CharUnicodeInfo.GetUnicodeCategory(c);
                if (uc != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }
            return sb.ToString().Normalize(NormalizationForm.FormC);
        }

        private static int CountHoles(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return 0;
            }

            string normalized = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (char c in normalized)
            {
                var uc = CharUnicodeInfo.GetUnicodeCategory(c);
                if (uc != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }

            string cleaned = sb.ToString().Normalize(NormalizationForm.FormC).ToUpperInvariant();
            int total = 0;
            foreach (char ch in cleaned)
            {
                switch (ch)
                {
                    case 'A':
                    case 'D':
                    case 'O':
                    case 'P':
                    case 'Q':
                    case 'R':
                        total += 1;
                        break;
                    case 'B':
                        total += 2;
                        break;
                }
            }
            return total;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string fileName = "Saida_Teste_Cezar.txt";
                bool newFile = !System.IO.File.Exists(fileName);
                using (var sw = new System.IO.StreamWriter(fileName, append: true, encoding: Encoding.UTF8))
                {
                    string currentText = txtInput?.Text ?? string.Empty;
                    string textNotAccent = RemoveAccents(currentText);
                    int quantidadeBuracos = CountHoles(currentText);

                    if (!newFile)
                    {
                        sw.WriteLine(new string('-', 30));
                    }

                    sw.WriteLine("Texto: " + currentText);
                    sw.WriteLine("Quantidade de buracos: " + quantidadeBuracos);
                    sw.WriteLine("Texto sem acentos: " + textNotAccent);
                }

                MessageBox.Show("Salvo em: " + System.IO.Path.GetFullPath(fileName), "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
