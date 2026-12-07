using Microsoft.AspNetCore.Mvc;
using MovieInfo.Core.Interfaces;
using MovieInfo.Data.Context;
using MovieInfo.Presentation.Controllers.v1;
using MovieInfo.Service.Contracts;
using MovieInfo.Services;
using System;
using System.IO;
using System.Linq;
using System.Reflection;

namespace MovieInfo.Tests;

/// <summary>
/// Vad dessa 4 arkitekturtester garanterar
/// </summary>
/// <remarks>
/// • Presentation_ShouldNotReference_DataOrCoreAssemblies: Failar bygget om någon lägger till en projektreferens till MovieInfo.Data eller MovieInfo.Core i MovieInfo.Presentation.
/// • Controllers_ShouldOnlyDependOn_IServiceManager: Kontrollerar alla controllers i MovieInfo.Presentation och bevisar att ingen av dem injicerar IUnitOfWork eller MovieInfoDbContext (uppfyller punkt 7 i Del 8 automatiskt!).
/// • Services_ShouldNotReference_DataOrPresentationAssemblies: Säkerställer att servicelagret aldrig pratar direkt med EF Core / MovieInfoDbContext utan alltid går via IUnitOfWork.
/// • Core_ShouldNotDependOn_AnyOuterLayers: Garanterar att domänkärnan är helt oberoende av alla yttre lager.
/// </remarks>


public class ArchitectureTests
{
    private static readonly Assembly CoreAssembly = typeof(IUnitOfWork).Assembly;
    private static readonly Assembly DataAssembly = typeof(MovieInfoDbContext).Assembly;
    private static readonly Assembly ServiceContractsAssembly = typeof(IServiceManager).Assembly;
    private static readonly Assembly ServicesAssembly = typeof(ServiceManager).Assembly;
    private static readonly Assembly PresentationAssembly = typeof(MoviesController).Assembly;

    [Theory]
    [InlineData("MovieInfo.Shared", "MovieInfo.Core.csproj")]
    [InlineData("MovieInfo.Shared", "MovieInfo.Data.csproj")]
    [InlineData("MovieInfo.Shared", "MovieInfo.Services.csproj")]
    [InlineData("MovieInfo.Shared", "MovieInfo.Service.Contracts.csproj")]
    [InlineData("MovieInfo.Shared", "MovieInfo.Presentation.csproj")]
    [InlineData("MovieInfo.Shared", "MovieInfo.API.csproj")]
    [InlineData("MovieInfo.Core", "MovieInfo.Data.csproj")]
    [InlineData("MovieInfo.Core", "MovieInfo.Services.csproj")]
    [InlineData("MovieInfo.Core", "MovieInfo.Service.Contracts.csproj")]
    [InlineData("MovieInfo.Core", "MovieInfo.Presentation.csproj")]
    [InlineData("MovieInfo.Core", "MovieInfo.API.csproj")]
    [InlineData("MovieInfo.Service.Contracts", "MovieInfo.Core.csproj")]
    [InlineData("MovieInfo.Service.Contracts", "MovieInfo.Data.csproj")]
    [InlineData("MovieInfo.Service.Contracts", "MovieInfo.Services.csproj")]
    [InlineData("MovieInfo.Service.Contracts", "MovieInfo.Presentation.csproj")]
    [InlineData("MovieInfo.Service.Contracts", "MovieInfo.API.csproj")]
    [InlineData("MovieInfo.Presentation", "MovieInfo.Data.csproj")]
    [InlineData("MovieInfo.Presentation", "MovieInfo.Core.csproj")]
    [InlineData("MovieInfo.Presentation", "MovieInfo.Services.csproj")]
    [InlineData("MovieInfo.Presentation", "MovieInfo.API.csproj")]
    [InlineData("MovieInfo.Services", "MovieInfo.Data.csproj")]
    [InlineData("MovieInfo.Services", "MovieInfo.Presentation.csproj")]
    [InlineData("MovieInfo.Services", "MovieInfo.API.csproj")]
    [InlineData("MovieInfo.Data", "MovieInfo.Services.csproj")]
    [InlineData("MovieInfo.Data", "MovieInfo.Service.Contracts.csproj")]
    [InlineData("MovieInfo.Data", "MovieInfo.Presentation.csproj")]
    [InlineData("MovieInfo.Data", "MovieInfo.API.csproj")]
    public void ProjectCsproj_ShouldNotContain_ForbiddenProjectReferences(
        string projectName,
        string forbiddenCsprojReference)
    {
        var solutionRoot = FindSolutionRoot();
        var csprojPath = Path.Combine(solutionRoot, projectName, $"{projectName}.csproj");

        Assert.True(File.Exists(csprojPath), $"Could not find project file at '{csprojPath}'.");

        var csprojContent = File.ReadAllText(csprojPath);
        Assert.DoesNotContain(forbiddenCsprojReference, csprojContent, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Controllers_ShouldOnlyDependOn_IServiceManager()
    {
        var controllers = PresentationAssembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false }
                     && typeof(ControllerBase).IsAssignableFrom(t));

        Assert.NotEmpty(controllers);

        foreach (var controller in controllers)
        {
            var parameterTypes = controller.GetConstructors()
                .SelectMany(c => c.GetParameters())
                .Select(p => p.ParameterType)
                .ToList();

            Assert.DoesNotContain(typeof(IUnitOfWork), parameterTypes);
            Assert.DoesNotContain(typeof(MovieInfoDbContext), parameterTypes);
            Assert.All(parameterTypes, paramType => Assert.Equal(typeof(IServiceManager), paramType));
        }
    }

    [Fact]
    public void Presentation_ShouldNotReference_DataOrCoreAssemblies()
    {
        var referencedAssemblies = PresentationAssembly
            .GetReferencedAssemblies()
            .Select(a => a.Name)
            .ToHashSet();

        Assert.DoesNotContain(DataAssembly.GetName().Name, referencedAssemblies);
        Assert.DoesNotContain(CoreAssembly.GetName().Name, referencedAssemblies);
    }

    [Fact]
    public void Services_ShouldNotReference_DataOrPresentationAssemblies()
    {
        var referencedAssemblies = ServicesAssembly
            .GetReferencedAssemblies()
            .Select(a => a.Name)
            .ToHashSet();

        Assert.DoesNotContain(DataAssembly.GetName().Name, referencedAssemblies);
        Assert.DoesNotContain(PresentationAssembly.GetName().Name, referencedAssemblies);
    }

    [Fact]
    public void Core_ShouldNotDependOn_AnyOuterLayers()
    {
        var referencedAssemblies = CoreAssembly
            .GetReferencedAssemblies()
            .Select(a => a.Name)
            .ToHashSet();

        Assert.DoesNotContain(DataAssembly.GetName().Name, referencedAssemblies);
        Assert.DoesNotContain(ServicesAssembly.GetName().Name, referencedAssemblies);
        Assert.DoesNotContain(ServiceContractsAssembly.GetName().Name, referencedAssemblies);
        Assert.DoesNotContain(PresentationAssembly.GetName().Name, referencedAssemblies);
    }

    private static string FindSolutionRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (dir.GetFiles("*.sln").Length > 0 || dir.GetFiles("*.slnx").Length > 0)
            {
                return dir.FullName;
            }

            dir = dir.Parent;
        }

        throw new DirectoryNotFoundException("Could not locate the solution root directory.");
    }
}

