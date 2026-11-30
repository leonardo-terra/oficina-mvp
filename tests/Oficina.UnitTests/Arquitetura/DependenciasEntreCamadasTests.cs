using Oficina.Application;
using Oficina.Domain;

namespace Oficina.UnitTests.Arquitetura;

public class DependenciasEntreCamadasTests
{
    [Fact]
    public void Domain_nao_referencia_outras_camadas_nem_frameworks()
    {
        var refs = typeof(AssemblyDomain).Assembly.GetReferencedAssemblies().Select(a => a.Name!);
        Assert.DoesNotContain(refs, n => n.StartsWith("Oficina.") || n.StartsWith("Microsoft.") || n.StartsWith("Npgsql"));
    }

    [Fact]
    public void Application_referencia_apenas_Domain_entre_os_projetos()
    {
        var refs = typeof(AssemblyApplication).Assembly.GetReferencedAssemblies().Select(a => a.Name!)
            .Where(n => n.StartsWith("Oficina."));
        Assert.All(refs, n => Assert.Equal("Oficina.Domain", n));
    }
}
