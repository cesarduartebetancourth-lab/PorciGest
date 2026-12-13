using System.ComponentModel.DataAnnotations;
namespace PorciGest.Models;

public static class Roles
{
    public const string Admin = "Administrador";
    public const string Encargado = "Encargado";
    public const string Veterinario = "Veterinario";
    public const string Todos = Admin + "," + Encargado + "," + Veterinario;
    public static readonly string[] Lista = { Admin, Encargado, Veterinario };
}

public enum CategoriaAnimal { Lechón, Destete, Engorde, Reproductora, Verraco }
public enum Sexo { Hembra, Macho }
public enum EstadoAnimal { Sano, [Display(Name = "En observación")] Observacion, Enfermo, Vendido, Muerto }
public enum EstadoServicio { Gestante, Parida, Repetición, Aborto }
public enum TipoMovimiento { Entrada, Salida }
public enum TipoEvento { Vacuna, Tratamiento, Desparasitación, Diagnóstico }

public class Corral
{
    public int Id { get; set; }
    [Required, StringLength(40)] public string Nombre { get; set; } = "";
    [Range(1, 1000)] public int Capacidad { get; set; } = 10;
}

public class Animal
{
    public int Id { get; set; }
    [Required, StringLength(20)] public string Arete { get; set; } = "";
    public CategoriaAnimal Categoria { get; set; }
    public Sexo Sexo { get; set; }
    [Display(Name = "Fecha de nacimiento")] public DateOnly FechaNacimiento { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    [Range(0.1, 500), Display(Name = "Peso (kg)")] public decimal PesoKg { get; set; }
    [Display(Name = "Corral")] public int? CorralId { get; set; }
    public Corral? Corral { get; set; }
    public EstadoAnimal Estado { get; set; }
[StringLength(60)]
public string? Raza { get; set; }

// Historial sanitario del animal
public ICollection<EventoSanitario> EventosSanitarios { get; set; }
    = new List<EventoSanitario>();
}

public class EventoSanitario
{
    public int Id { get; set; }
    public int AnimalId { get; set; }
    public Animal? Animal { get; set; }
    public TipoEvento Tipo { get; set; }
    [StringLength(200)] public string? Diagnostico { get; set; }
    [StringLength(100)] public string? Producto { get; set; }
    [StringLength(60)] public string? Dosis { get; set; }
    public DateOnly Fecha { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    [Display(Name = "Fin del período de retiro")] public DateOnly? FechaRetiro { get; set; }
    public string? RegistradoPor { get; set; }
}

public class Producto
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Nombre { get; set; } = "";
    [StringLength(40)] public string Categoria { get; set; } = "Alimento"; // Alimento, Medicamento, Vacuna, Insumo
    [StringLength(20)] public string Unidad { get; set; } = "kg";
    public decimal Existencia { get; set; }
    [Display(Name = "Mínimo")] public decimal Minimo { get; set; }
    [Display(Name = "Costo unitario")] public decimal CostoUnitario { get; set; }
}

public class MovimientoInventario
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    public Producto? Producto { get; set; }
    public TipoMovimiento Tipo { get; set; }
    [Range(0.01, 1000000)] public decimal Cantidad { get; set; }
    public DateOnly Fecha { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    [StringLength(200)] public string? Nota { get; set; }
}

public class Racion
{
    public int Id { get; set; }
    public int CorralId { get; set; }
    public Corral? Corral { get; set; }
    public int ProductoId { get; set; }
    public Producto? Producto { get; set; }
    [Display(Name = "Kg por animal")] public decimal KgPorAnimal { get; set; }
    [Display(Name = "Kg totales")] public decimal KgTotal { get; set; }
    public DateOnly Fecha { get; set; } = DateOnly.FromDateTime(DateTime.Today);
}

public class Servicio
{
    public int Id { get; set; }
    [Display(Name = "Hembra")] public int HembraId { get; set; }
    public Animal? Hembra { get; set; }
    [Display(Name = "Macho")] public int? MachoId { get; set; }
    public Animal? Macho { get; set; }
    public DateOnly Fecha { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    [Display(Name = "Parto estimado")] public DateOnly FechaPartoEstimada { get; set; } // servicio + 114 días
    public EstadoServicio Estado { get; set; }
}

public class Parto
{
    public int Id { get; set; }
    public int ServicioId { get; set; }
    public Servicio? Servicio { get; set; }
    public DateOnly Fecha { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    [Display(Name = "Nacidos vivos")] public int NacidosVivos { get; set; }
    [Display(Name = "Nacidos muertos")] public int NacidosMuertos { get; set; }
    public int Momias { get; set; }
}

public class Costo
{
    public int Id { get; set; }
    public DateOnly Fecha { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    [StringLength(40)] public string Rubro { get; set; } = "Alimentación"; // Alimentación, Mano de obra, Sanidad, Otros
    [Range(0, 100000000)] public decimal Monto { get; set; }
    [StringLength(200)] public string? Descripcion { get; set; }
}

public class Alerta
{
    public int Id { get; set; }
    [Required, StringLength(200)] public string Titulo { get; set; } = "";
    [StringLength(40)] public string Tipo { get; set; } = "General"; // Parto, Vacuna, Inventario, Pesaje...
    [Display(Name = "Fecha límite")] public DateOnly FechaLimite { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public bool Completada { get; set; }
}
