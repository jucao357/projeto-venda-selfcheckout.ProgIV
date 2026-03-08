using System.Windows;
using umfg.venda.app.Abstracts;
using umfg.venda.app.ViewModels;

namespace umfg.venda.app.Commands
{
    internal sealed class ConfirmarPagamentoCommand : AbstractCommand
    {
        private readonly ReceberPedidoViewModel _vm;

        public ConfirmarPagamentoCommand(ReceberPedidoViewModel vm)
        {
            _vm = vm;
        }

        public override void Execute(object? parameter)
        {
            _vm.ProcessarPagamento();
            }
        }
    }