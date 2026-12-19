using Mapster;
using Portfolio.Application.Features.Experiences.Dtos;
using Portfolio.Application.Features.Projects.Dtos;
using Portfolio.Application.Features.Skills.Dtos;
using Portfolio.Domain.Entities;

namespace Portfolio.Application.Common.Mappings;

public class MapsterRegister : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Project, ProjectDto>()
            .Map(dest => dest.Technologies, src => src.Technologies.Select(t => t.Name));

        config.NewConfig<Skill, SkillDto>();

        config.NewConfig<Experience, ExperienceDto>();
    }
}
