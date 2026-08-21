namespace SistemaAlmacen.MVC.Models;

public record FieldDefinition(string Name, string Label, string Type = "text", bool Required = true, string? Options = null);
public record ModuleDefinition(string Key, string Title, string IdField, IReadOnlyList<FieldDefinition> Fields);

public static class Modules
{
    public static readonly IReadOnlyDictionary<string, ModuleDefinition> All = new Dictionary<string, ModuleDefinition>(StringComparer.OrdinalIgnoreCase)
    {
        ["categorias"] = new("categorias", "Categorías", "idCategoria", [new("nombre", "Nombre"), new("descripcion", "Descripción", "textarea", false)]),
        ["ubicaciones"] = new("ubicaciones", "Ubicaciones", "idUbicacion", [new("nombre", "Nombre"), new("descripcion", "Descripción", "textarea", false)]),
        ["bienes"] = new("bienes", "Bienes", "idBien", [new("codigo", "Código"), new("nombre", "Nombre"), new("descripcion", "Descripción", "textarea", false), new("marca", "Marca", "text", false), new("modelo", "Modelo", "text", false), new("idCategoria", "ID categoría", "number"), new("idUbicacion", "ID ubicación", "number"), new("stock", "Stock", "number"), new("estado", "Estado", "select", true, "Disponible|Inactivo")]),
        ["movimientos"] = new("movimientos", "Movimientos", "idMovimiento", [new("tipoMovimiento", "Tipo", "select", true, "ENTRADA|SALIDA"), new("idUsuario", "ID usuario", "number"), new("observacion", "Observación", "textarea", false)]),
        ["requerimientos"] = new("requerimientos", "Requerimientos", "idRequerimiento", [new("idUsuario", "ID usuario", "number"), new("estado", "Estado", "select", true, "PENDIENTE|ATENDIDO|RECHAZADO"), new("observacion", "Observación", "textarea", false)]),
        ["usuarios"] = new("usuarios", "Usuarios", "idUsuario", [new("nombre", "Nombre"), new("apellido", "Apellido"), new("usuarioNombre", "Usuario"), new("password", "Contraseña", "password"), new("idRol", "ID rol", "number"), new("estado", "Activo", "checkbox", false)]),
        ["roles"] = new("roles", "Roles", "idRol", [new("nombre", "Nombre"), new("descripcion", "Descripción", "textarea", false), new("estado", "Activo", "checkbox", false)])
    };
}
