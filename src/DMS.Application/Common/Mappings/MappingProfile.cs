using System.Reflection;
using AutoMapper;

namespace DMS.Application.Common.Mappings;

public static class MappingDefaults
{
    /// <summary>
    /// Recursion guard (GHSA-rvv3-g6hj-g44x). No model here nests anywhere near this deep,
    /// so the cap only ever trips on a hostile payload.
    /// </summary>
    public const int MaxDepth = 32;
}

/// <summary>
/// Implemented by read DTOs: creates <c>TSource -&gt; this</c>.
/// </summary>
public interface IMapFrom<TSource>
{
    void MapFrom(Profile profile) => profile.CreateMap(typeof(TSource), GetType()).MaxDepth(MappingDefaults.MaxDepth);
}

/// <summary>
/// Implemented by request models: creates <c>this -&gt; TDestination</c>.
/// <para>
/// Because one request type serves both POST and PUT, members the caller left blank are
/// skipped: an update that omits a field leaves the stored value alone instead of erasing it.
/// This matters for server-owned values such as a patient's MRN, which a client has no way
/// to supply. Note that non-string value types carry no "absent" state, so numbers, dates
/// and enums must always be sent on an update.
/// </para>
/// </summary>
public interface IMapTo<TDestination>
{
    void MapTo(Profile profile) => profile.CreateMap(GetType(), typeof(TDestination))
        .MaxDepth(MappingDefaults.MaxDepth)
        .ForAllMembers(options => options.Condition((_, _, sourceMember) => sourceMember is not (null or "")));
}

/// <summary>
/// Scans the Application assembly and registers every <see cref="IMapFrom{T}"/> /
/// <see cref="IMapTo{T}"/> implementation, so adding a DTO never means editing a central
/// mapping file. A type may override <c>MapFrom</c>/<c>MapTo</c> to customise its mapping.
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        Apply(Assembly.GetExecutingAssembly(), typeof(IMapFrom<>), nameof(IMapFrom<object>.MapFrom));
        Apply(Assembly.GetExecutingAssembly(), typeof(IMapTo<>), nameof(IMapTo<object>.MapTo));
    }

    private void Apply(Assembly assembly, Type markerType, string methodName)
    {
        var types = assembly.GetExportedTypes()
            .Where(t => t is { IsAbstract: false, IsInterface: false })
            .Where(t => t.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == markerType))
            .ToList();

        foreach (var type in types)
        {
            var instance = Activator.CreateInstance(type);

            var declaredMethod = type.GetMethod(methodName, BindingFlags.Public | BindingFlags.Instance, new[] { typeof(Profile) });
            if (declaredMethod is not null && declaredMethod.DeclaringType == type)
            {
                declaredMethod.Invoke(instance, new object[] { this });
                continue;
            }

            foreach (var markerInterface in type.GetInterfaces()
                         .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == markerType))
            {
                markerInterface.GetMethod(methodName)?.Invoke(instance, new object[] { this });
            }
        }
    }
}
