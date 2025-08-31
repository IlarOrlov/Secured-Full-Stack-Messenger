using AutoMapper;
using DomainModels;
using DomainModels.DTOs.Chat;
using DomainModels.DTOs.Contact;
using DomainModels.DTOs.Message;
using DomainModels.DTOs.MessageAttachment;
using DomainModels.DTOs.MessageEdit;
using DomainModels.DTOs.MessageReaction;
using DomainModels.DTOs.User;
using DomainModels.DTOs.UserChat;

namespace WixardWebAPI.MappingProfiles
{
    public class WixardMappingProfile : Profile
    {
        public WixardMappingProfile()
        {
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<Chat, ChatDto>().ReverseMap();
            CreateMap<Contact, ContactDto>().ReverseMap();
            CreateMap<Message, MessageDto>().ReverseMap();
            CreateMap<MessageAttachment, MessageAttachmentDto>().ReverseMap();
            CreateMap<MessageEdit, MessageEditDto>().ReverseMap();
            CreateMap<MessageReaction, MessageReactionDto>().ReverseMap();
            CreateMap<UserChat, UserChatDto>().ReverseMap();
        }
    }
}