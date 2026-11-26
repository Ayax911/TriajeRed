using System.Reflection;
using NetArchTest.Rules;
using TriajeRed.Api.Controladores;
using TriajeRed.Aplicacion.CasosDeUso;
using TriajeRed.Dominio.Triaje;
using TriajeRed.Infraestructura.Cola;
using TriajeRed.Worker;

namespace TriajeRed.Arquitectura.Tests;

public class ReglasDeArquitecturaTests
{
    private static readonly Assembly Dominio = typeof(NivelUrgencia).Assembly;
    private static readonly Assembly Aplicacion = typeof(ClasificarYAsignar).Assembly;
    private static readonly Assembly Infraestructura = typeof(ColaSolicitudesSqlServer).Assembly;
    private static readonly Assembly Api = typeof(TriajesController).Assembly;
    private static readonly Assembly Worker = typeof(DesencoladorService).Assembly;


    private static Types Tipos(Assembly a) => Types.InAssembly(a).That().MeetCustomRule(new ExcluyePrograma());

    private sealed class ExcluyePrograma : ICustomRule
    {
        public bool MeetsRule(Mono.Cecil.TypeDefinition t) => t.Name != "Program" && !t.Name.StartsWith("<Program>");
    }

    private static void AssertOk(TestResult r) =>
        Assert.True(r.IsSuccessful, "Violan: " + string.Join(", ", r.FailingTypeNames ?? []));

    [Fact]
    public void Dominio_no_depende_de_capas_externas_ni_de_frameworks()
    {
        var r = Tipos(Dominio).ShouldNot().HaveDependencyOnAny(
            "TriajeRed.Aplicacion", "TriajeRed.Infraestructura", "TriajeRed.Api", "TriajeRed.Worker",
            "Microsoft.EntityFrameworkCore", "Microsoft.AspNetCore", "System.Net.Http").GetResult();
        AssertOk(r);
    }

    [Fact]
    public void Aplicacion_no_depende_de_infraestructura_ni_hosts_ni_frameworks()
    {
        var r = Tipos(Aplicacion).ShouldNot().HaveDependencyOnAny(
            "TriajeRed.Infraestructura", "TriajeRed.Api", "TriajeRed.Worker",
            "Microsoft.EntityFrameworkCore", "Microsoft.AspNetCore").GetResult();
        AssertOk(r);
    }

    [Fact]
    public void Controladores_no_dependen_de_Infraestructura()
    {
        var tipos = Tipos(Api).And().ResideInNamespace("TriajeRed.Api.Controladores");
        Assert.NotEmpty(tipos.GetTypes());
        AssertOk(tipos.ShouldNot().HaveDependencyOn("TriajeRed.Infraestructura").GetResult());
    }

    [Fact]
    public void Api_y_Worker_no_se_referencian_entre_si()
    {
        AssertOk(Tipos(Api).ShouldNot().HaveDependencyOn("TriajeRed.Worker").GetResult());
        AssertOk(Tipos(Worker).ShouldNot().HaveDependencyOn("TriajeRed.Api").GetResult());
    }

    [Fact]
    public void Todo_tipo_de_Puertos_es_una_interfaz()
    {
        var tipos = Tipos(Aplicacion).And().ResideInNamespace("TriajeRed.Aplicacion.Puertos");
        Assert.NotEmpty(tipos.GetTypes());
        AssertOk(tipos.Should().BeInterfaces().GetResult());
    }
}
