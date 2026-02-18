using System;
using System.Text.RegularExpressions;
using System.Windows;

namespace Cadrastro_Produto
{
    public partial class MainWindow : Window
    {

        private int editingIndex = -1;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnAdicionar_Click(object sender, RoutedEventArgs e)
        {
            string tipo = rbCliente.IsChecked == true ? "Cliente" : "Produto";
            string nome = txtNome.Text?.Trim() ?? "";
            string idade = txtIdade.Text?.Trim() ?? "";
            string email = txtEmail.Text?.Trim() ?? "";

            // 1. Validação de Nome
            if (string.IsNullOrEmpty(nome))
            {
                MessageBox.Show("Informe o nome antes de adicionar.", "Validação", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 2. Validação de Idade 
            if (!string.IsNullOrEmpty(idade))
            {
                if (!int.TryParse(idade, out int idadeConvertida) || idadeConvertida < 0 || idadeConvertida > 120)
                {
                    MessageBox.Show("Por favor, insira uma idade válida (entre 0 e 120).", "Validação de Idade", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            // 3. Validação de E-mail 
            if (!string.IsNullOrEmpty(email))
            {
                string padraoEmail = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                if (!Regex.IsMatch(email, padraoEmail))
                {
                    MessageBox.Show("O formato do e-mail é inválido.", "Validação de E-mail", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            string item = $"{tipo} - Nome: {nome}";
            if (!string.IsNullOrEmpty(idade)) item += $", Idade: {idade}";
            if (!string.IsNullOrEmpty(email)) item += $", E-Mail: {email}";

            if (editingIndex >= 0)
            {
                listRegistros.Items[editingIndex] = item;
                ResetEditingState();
            }
            else
            {
                listRegistros.Items.Add(item);
            }

            LimparCampos();
        }

        private void LimparCampos()
        {
            txtNome.Clear();
            txtIdade.Clear();
            txtEmail.Clear();
            txtNome.Focus();
        }

        private void btnLimpar_Click(object sender, RoutedEventArgs e)
        {
            txtNome.Clear();
            txtIdade.Clear();
            txtEmail.Clear();
            ResetEditingState();
            txtNome.Focus();
        }

        private void btnEditar_Click(object sender, RoutedEventArgs e)
        {
            if (listRegistros.SelectedIndex < 0)
            {
                MessageBox.Show("Selecione um registro para editar.", "Editar", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var selected = listRegistros.SelectedItem?.ToString() ?? "";
            if (TryParseItem(selected, out var tipo, out var nome, out var idade, out var email))
            {
                rbCliente.IsChecked = tipo == "Cliente";
                rbProduto.IsChecked = tipo == "Produto";
                txtNome.Text = nome;
                txtIdade.Text = idade;
                txtEmail.Text = email;

                editingIndex = listRegistros.SelectedIndex;
                btnAdicionar.Content = "SALVAR";
            }
            else
            {
                MessageBox.Show("Não foi possível interpretar o registro selecionado.", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnDeletar_Click(object sender, RoutedEventArgs e)
        {
            if (listRegistros.SelectedIndex < 0)
            {
                MessageBox.Show("Selecione um registro para deletar.", "Deletar", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show("Deseja apagar o registro selecionado?", "Confirmação", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                listRegistros.Items.RemoveAt(listRegistros.SelectedIndex);
                ResetEditingState();
            }
        }


        private bool TryParseItem(string item, out string tipo, out string nome, out string idade, out string email)
        {
            tipo = nome = idade = email = string.Empty;
            if (string.IsNullOrWhiteSpace(item))
                return false;


            var m = Regex.Match(item, @"^(?<tipo>[^-]+) - Nome: (?<nome>[^,]+)(?:, Idade: (?<idade>[^,]+))?(?:, E-Mail: (?<email>.+))?$");
            if (!m.Success)
                return false;

            tipo = m.Groups["tipo"].Value.Trim();
            nome = m.Groups["nome"].Value.Trim();
            idade = m.Groups["idade"].Value.Trim();
            email = m.Groups["email"].Value.Trim();
            return true;
        }


        private void ResetEditingState()
        {
            editingIndex = -1;
            btnAdicionar.Content = "ADICIONAR";
            listRegistros.SelectedIndex = -1;
        }

        private void txtNome_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {


        }
    }
}