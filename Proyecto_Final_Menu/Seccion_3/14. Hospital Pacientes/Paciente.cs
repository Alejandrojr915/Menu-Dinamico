namespace Proyecto_Final_Menu.Seccion_3._14._Hospital_Pacientes
{

    public class Paciente : Persona
    {

        private string numeroExpediente;
        private string diagnostico;

        public Paciente(string nombre, int edad, string numeroExpediente, string diagnostico)
            : base(nombre, edad)
        {
            this.numeroExpediente = numeroExpediente;
            this.diagnostico = diagnostico;
        }

        public string GetNumeroExpediente() { return numeroExpediente; }
        public void SetNumeroExpediente(string numero) { this.numeroExpediente = numero; }

        public string GetDiagnostico() { return diagnostico; }
        public void SetDiagnostico(string diagnostico) { this.diagnostico = diagnostico; }

        public bool EsMayorEdad()
        {
            return GetEdad() >= 18;
        }

        public string GetInfo()
        {
            string mayorEdad = EsMayorEdad() ? "Mayor de edad" : "Menor de edad";
            return $"{ObtenerDatos()} | Expediente: {numeroExpediente} | " +
                   $"Diagnóstico: {diagnostico} | {mayorEdad}";
        }
    }
}
