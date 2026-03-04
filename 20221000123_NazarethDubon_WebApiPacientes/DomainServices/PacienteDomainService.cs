using _20221000123_NazarethDubon_WebApiPacientes.Models;

namespace _20221000123_NazarethDubon_WebApiPacientes.DomainServices;

public class PacienteDomainService
{
    public void ValidarPaciente(Paciente paciente)
    {
        if (string.IsNullOrEmpty(paciente.NombreCompleto))
            throw new Exception("El nombre completo no puede estar vacío");

        if (string.IsNullOrEmpty(paciente.NumeroIdentidad) || paciente.NumeroIdentidad.Length != 13)
            throw new Exception("La identidad debe tener 13 caracteres");

        if (string.IsNullOrEmpty(paciente.Telefono) || paciente.Telefono.Length < 8)
            throw new Exception("El teléfono debe tener al menos 8 dígitos");

        if (paciente.FechaNacimiento > DateTime.Now)
            throw new Exception("Fecha de nacimiento no válida");


    }
}
