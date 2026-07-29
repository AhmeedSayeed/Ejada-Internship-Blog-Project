using AutoMapper;
using Contract;
using Web.ViewModel;

namespace Web.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<RegisterViewModel, RegisterRequestDto>();
            CreateMap<LoginViewModel, LoginRequestDto>();

            CreateMap<MyProfileResponseDto, MyProfileViewModel>();
            CreateMap<MyProfileResponseDto, UpdateProfileViewModel>()
                .ForMember(dest => dest.CurrentImageUrl, opt => opt.MapFrom(src => src.ProfileImageUrl))
                .ForMember(dest => dest.CurrentUserName, opt => opt.MapFrom(src => src.UserName));
            CreateMap<UpdateProfileViewModel, UpdateProfileDto>();

            CreateMap<PublicProfileResponseDto, PublicProfileViewModel>();

            CreateMap<PostDetailsDto, PostDetailsViewModel>();
            CreateMap<PostDetailsDto, PostFormViewModel>();
            CreateMap<PostFormViewModel, CreatePostDto>();
            CreateMap<PostFormViewModel, UpdatePostDto>();
        }
    }
}