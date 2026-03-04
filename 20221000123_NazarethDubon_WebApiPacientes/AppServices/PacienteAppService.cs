using _20221000123_NazarethDubon_WebApiPacientes.Models;
using _20221000123_NazarethDubon_WebApiPacientes.DomainServices;


namespace _20221000123_NazarethDubon_WebApiPacientes.AppServices;

public class PacienteAppService
{
    private readonly List<Paciente> _pacientes = new()
        {
            new Paciente{Id=1,NombreCompleto="Lilian Juarez",NumeroIdentidad="1234567891234", FechaNacimiento=new DateTime(1996,1,1), Telefono="98736167",Activo=true},
            new Paciente{Id=2,NombreCompleto="Ritza Gallardo",NumeroIdentidad="1234567841734", FechaNacimiento=new DateTime(2000,2,2), Telefono="98734167",Activo=true},
            new Paciente{Id=3,NombreCompleto="Reina Acosta",NumeroIdentidad="1234563456234", FechaNacimiento=new DateTime(1985,4,4), Telefono="98736167",Activo=false}

        };
    private readonly PacienteDomainService _domainService = new();
    public List<Paciente> Listar() => _pacientes;
    public Paciente? ObtenerPorId(int id) => _pacientes.FirstOrDefault(p => p.Id == id);
    public void Agregar(Paciente paciente)
    {
        _domainService.ValidarPaciente(paciente);
        _pacientes.Add(paciente);
    }
    public void Modificar(Paciente paciente)
    {
        _domainService.ValidarPaciente(paciente);
        var existente = ObtenerPorId(paciente.Id);
        if (existente != null)
        {
            existente.NombreCompleto = paciente.NombreCompleto;
            existente.NumeroIdentidad = paciente.NumeroIdentidad;
            existente.Telefono = paciente.Telefono;
            existente.Activo = paciente.Activo;
        }

    }
    public void Eliminar(int id) => _pacientes.RemoveAll(p => p.Id == id);
}

