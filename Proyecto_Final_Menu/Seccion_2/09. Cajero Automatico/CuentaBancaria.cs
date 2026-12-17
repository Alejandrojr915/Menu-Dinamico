namespace Proyecto_Final_Menu.Seccion_2._9._Cajero_Automatico
{
    public class CuentaBancaria
    {

        private string titular;
        private string numeroCuenta;
        private double saldo;

        public CuentaBancaria(string titular, string numeroCuenta, double saldo)
        {
            this.titular = titular;
            this.numeroCuenta = numeroCuenta;
            this.saldo = saldo;
        }

        public string GetTitular() { return titular; }
        public void SetTitular(string titular) { this.titular = titular; }

        public string GetNumeroCuenta() { return numeroCuenta; }
        public void SetNumeroCuenta(string numero) { this.numeroCuenta = numero; }

        public double GetSaldo() { return saldo; }
        public void SetSaldo(double saldo) { this.saldo = saldo; }

        public string Depositar(double cantidad)
        {
            saldo += cantidad;
            return $"Depósito exitoso. Nuevo saldo: ${saldo:F2}";
        }

        public string Retirar(double cantidad)
        {
            if (saldo >= cantidad)
            {
                saldo -= cantidad;
                return $"Retiro exitoso. Nuevo saldo: ${saldo:F2}";
            }
            else
            {
                return $"Error: Saldo insuficiente. Saldo actual: ${saldo:F2}";
            }
        }

        public string ConsultarSaldo()
        {
            return $"Saldo actual de la cuenta {numeroCuenta}: ${saldo:F2}";
        }

        public string GetInfo()
        {
            return $"Titular: {titular} | Cuenta: {numeroCuenta} | Saldo: ${saldo:F2}";
        }
    }
}
