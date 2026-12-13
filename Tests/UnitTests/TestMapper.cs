using AutoMapper;
using EF.Mapping;
using Microsoft.Extensions.Logging.Abstractions;

namespace Tests.UnitTests
{
    // The real mapping profile, so that the controller tests also catch a missing map.
    internal static class TestMapper
    {
        public static IMapper Create()
        {
            return new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>(), NullLoggerFactory.Instance)
                .CreateMapper();
        }
    }
}
