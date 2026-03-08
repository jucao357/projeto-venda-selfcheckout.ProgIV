using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using umfg.venda.app.Abstracts;
using umfg.venda.app.Commands;
using umfg.venda.app.Interfaces;
using umfg.venda.app.Models;

namespace umfg.venda.app.ViewModels
{
    internal sealed class ReceberPedidoViewModel : AbstractViewModel
    {
        private PedidoModel _pedido;
        private string _nome = string.Empty;
        private string _numeroCartao = string.Empty;
        private string _cvv = string.Empty;
        private int _mesSelecionado = DateTime.Now.Month;
        private int _anoSelecionado = DateTime.Now.Year;

        public ReceberPedidoViewModel(IObserver observer, UserControl control, PedidoModel pedido)
            : base("Receber Pedido")
        {
            _pedido = pedido;
            UserControl = control;
            MainWindow = observer;
            Add(observer);
            ConfirmarPagamento = new ConfirmarPagamentoCommand(this);
        }

        public PedidoModel Pedido
        {
            get => _pedido;
            set => SetField(ref _pedido, value);
        }

        public string Nome
        {
            get => _nome;
            set => SetField(ref _nome, value);
        }

        public string NumeroCartao
        {
            get => _numeroCartao;
            set => SetField(ref _numeroCartao, value);
        }

        public string CVV
        {
            get => _cvv;
            set => SetField(ref _cvv, value);
        }

        public int MesSelecionado
        {
            get => _mesSelecionado;
            set => SetField(ref _mesSelecionado, value);
        }

        public int AnoSelecionado
        {
            get => _anoSelecionado;
            set => SetField(ref _anoSelecionado, value);
        }

        public List<int> Meses { get; } = Enumerable.Range(1, 12).ToList();
        public List<int> Anos { get; } = Enumerable.Range(DateTime.Now.Year, 10).ToList();

        public ConfirmarPagamentoCommand ConfirmarPagamento { get; }

        public void ProcessarPagamento()
        {
            try
            {
                var erros = new List<string>();

                if (string.IsNullOrWhiteSpace(Nome))
                    erros.Add("• Nome do titular é obrigatório.");

                var numeroLimpo = NumeroCartao?.Replace(" ", "").Replace("-", "") ?? string.Empty;
                if (!System.Text.RegularExpressions.Regex.IsMatch(numeroLimpo, @"^\d{16}$"))
                    erros.Add("• Número do cartão deve conter 16 dígitos numéricos.");
                else if (!ValidarLuhn(numeroLimpo))
                    erros.Add("• Número do cartão inválido.");

                var dataValidade = new DateTime(AnoSelecionado, MesSelecionado, 1)
                    .AddMonths(1).AddDays(-1);
                if (dataValidade < DateTime.Today)
                    erros.Add($"• Cartão vencido. Validade {MesSelecionado:D2}/{AnoSelecionado} é inferior à data atual.");

                if (!System.Text.RegularExpressions.Regex.IsMatch(CVV ?? string.Empty, @"^\d{3}$"))
                    erros.Add("• CVV deve conter exatamente 3 dígitos numéricos.");

                if (erros.Any())
                {
                    MessageBox.Show(
                        string.Join("\n", erros),
                        "Atenção — Campos inválidos",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                MessageBox.Show(
                    "Pagamento realizado com sucesso!\nObrigado pela sua compra.",
                    "Pagamento Aprovado",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                UserControl = null;
                Notify();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erro inesperado: {ex.Message}",
                    "Erro",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private static bool ValidarLuhn(string numero)
        {
            int soma = 0;
            bool dobrar = false;

            for (int i = numero.Length - 1; i >= 0; i--)
            {
                int digito = numero[i] - '0';
                if (dobrar)
                {
                    digito *= 2;
                    if (digito > 9) digito -= 9;
                }
                soma += digito;
                dobrar = !dobrar;
            }

            return soma % 10 == 0;
        }
    }
}