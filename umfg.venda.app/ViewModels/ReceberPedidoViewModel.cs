using System;
using System.Windows.Controls;
using umfg.venda.app.Abstracts;
using umfg.venda.app.Commands;
using umfg.venda.app.Interfaces;
using umfg.venda.app.Models;

namespace umfg.venda.app.ViewModels
{
    internal sealed class ReceberPedidoViewModel : AbstractViewModel
    {
        private PedidoModel _pedido = new();
        private string _numeroCartao = string.Empty;
        private string _cvv = string.Empty;
        private DateTime? _dataValidade = null;
        private string _nomeCartao = string.Empty;
        private int _tipoCartaoIdx = 0;
        private string _erroNumero = string.Empty;
        private string _erroCvv = string.Empty;
        private string _erroValidade = string.Empty;
        private string _erroNome = string.Empty;
        private string _erroTipo = string.Empty;

        public ConcluirPedidoCommand Concluir { get; private set; } = new();

        public int TipoCartaoIndex
        {
            get => _tipoCartaoIdx;
            set { SetField(ref _tipoCartaoIdx, value); ValidarTipo(); Concluir.RaiseCanExecuteChanged(); }
        }
        public string ErroTipo { get => _erroTipo; private set { SetField(ref _erroTipo, value); NotifyPropertyChanged(nameof(TemErroTipo)); } }
        public bool TemErroTipo => !string.IsNullOrEmpty(_erroTipo);
        private void ValidarTipo() => ErroTipo = _tipoCartaoIdx == 0 ? "Selecione o tipo de cartão." : string.Empty;

        public string NumeroCartao
        {
            get => _numeroCartao;
            set { SetField(ref _numeroCartao, value); ValidarNumero(); Concluir.RaiseCanExecuteChanged(); }
        }
        public string ErroNumero { get => _erroNumero; private set { SetField(ref _erroNumero, value); NotifyPropertyChanged(nameof(TemErroNumero)); } }
        public bool TemErroNumero => !string.IsNullOrEmpty(_erroNumero);
        private void ValidarNumero()
        {
            var n = _numeroCartao?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(n)) { ErroNumero = "O número do cartão é obrigatório."; return; }
            if (n.Length != 16 || !long.TryParse(n, out _)) { ErroNumero = "O número deve conter exatamente 16 dígitos."; return; }
            if (!Luhn(n)) { ErroNumero = "Número de cartão inválido."; return; }
            ErroNumero = string.Empty;
        }
        public bool ValidarCartao(string n) => !string.IsNullOrWhiteSpace(n) && n.Length == 16 && long.TryParse(n, out _) && Luhn(n);
        private static bool Luhn(string n)
        {
            int s = 0; bool d = false;
            for (int i = n.Length - 1; i >= 0; i--)
            {
                int x = int.Parse(n[i].ToString());
                if (d) { x *= 2; if (x > 9) x -= 9; }
                s += x; d = !d;
            }
            return s % 10 == 0;
        }

        public string CVV
        {
            get => _cvv;
            set { SetField(ref _cvv, value); ValidarCvv(); Concluir.RaiseCanExecuteChanged(); }
        }
        public string ErroCvv { get => _erroCvv; private set { SetField(ref _erroCvv, value); NotifyPropertyChanged(nameof(TemErroCvv)); } }
        public bool TemErroCvv => !string.IsNullOrEmpty(_erroCvv);
        private void ValidarCvv()
        {
            var c = _cvv?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(c)) { ErroCvv = "O CVV é obrigatório."; return; }
            if (c.Length != 3 || !int.TryParse(c, out _)) { ErroCvv = "O CVV deve conter exatamente 3 dígitos."; return; }
            ErroCvv = string.Empty;
        }
        public bool ValidarCVV(string c) => !string.IsNullOrWhiteSpace(c) && c.Length == 3 && int.TryParse(c, out _);

        public DateTime? DataValidade
        {
            get => _dataValidade;
            set { _dataValidade = value; ValidarValidade(); NotifyPropertyChanged(nameof(DataValidade)); Concluir.RaiseCanExecuteChanged(); }
        }
        public string ErroValidade { get => _erroValidade; private set { SetField(ref _erroValidade, value); NotifyPropertyChanged(nameof(TemErroValidade)); } }
        public bool TemErroValidade => !string.IsNullOrEmpty(_erroValidade);
        private void ValidarValidade()
        {
            if (!_dataValidade.HasValue) { ErroValidade = "A data de validade é obrigatória."; return; }
            var mesAtual = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var validade = new DateTime(_dataValidade.Value.Year, _dataValidade.Value.Month, 1);
            if (validade < mesAtual) { ErroValidade = "Cartão vencido! A validade deve ser maior ou igual ao mês atual."; return; }
            ErroValidade = string.Empty;
        }

        public string NomeCartao
        {
            get => _nomeCartao;
            set { SetField(ref _nomeCartao, value); ValidarNome(); Concluir.RaiseCanExecuteChanged(); }
        }
        public string ErroNome { get => _erroNome; private set { SetField(ref _erroNome, value); NotifyPropertyChanged(nameof(TemErroNome)); } }
        public bool TemErroNome => !string.IsNullOrEmpty(_erroNome);
        private void ValidarNome()
        {
            if (string.IsNullOrWhiteSpace(_nomeCartao)) { ErroNome = "O nome no cartão é obrigatório."; return; }
            if (_nomeCartao.Trim().Length < 3) { ErroNome = "O nome deve ter pelo menos 3 caracteres."; return; }
            ErroNome = string.Empty;
        }

        public PedidoModel Pedido { get => _pedido; set => SetField(ref _pedido, value); }

        public bool FormularioValido() =>
            _tipoCartaoIdx > 0 && string.IsNullOrEmpty(_erroTipo) &&
            ValidarCartao(_numeroCartao?.Trim() ?? string.Empty) && string.IsNullOrEmpty(_erroNumero) &&
            ValidarCVV(_cvv?.Trim() ?? string.Empty) && string.IsNullOrEmpty(_erroCvv) &&
            _dataValidade.HasValue && string.IsNullOrEmpty(_erroValidade) &&
            !string.IsNullOrWhiteSpace(_nomeCartao) && string.IsNullOrEmpty(_erroNome);

        public void IrParaHome()
        {
            if (MainWindow is MainWindowViewModel mainVm)
                mainVm.UserControl = null;
        }

        public ReceberPedidoViewModel(UserControl userControl, IObserver observer, PedidoModel pedido)
            : base("Receber Pedido")
        {
            UserControl = userControl ?? throw new ArgumentNullException(nameof(userControl));
            MainWindow = observer ?? throw new ArgumentNullException(nameof(observer));
            Pedido = pedido ?? throw new ArgumentNullException(nameof(pedido));
            Add(observer);
        }
    }
}