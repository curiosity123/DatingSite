using System.Collections.Generic;
using System.Linq;
using DatingSite_API.Dtos;
using DatingSite_API.Models;

namespace DatingSite_API.Helpers
{
    public static class DtoMappings
    {
        public static UserForListDto ToListDto(this User user)
        {
            if (user == null)
                return null;

            return new UserForListDto
            {
                Id = user.Id,
                UserName = user.UserName,
                Gender = user.Gender,
                Age = user.DateOfBirth.CalculateAge(),
                ZodiacSign = user.ZodiacSign,
                Created = user.Created,
                LastActive = user.LastActive,
                City = user.City,
                Country = user.Country,
                PhotoUrl = user.Photos?.FirstOrDefault(photo => photo.IsMain)?.Url
            };
        }

        public static UserForDetailsDto ToDetailsDto(this User user)
        {
            if (user == null)
                return null;

            return new UserForDetailsDto
            {
                Id = user.Id,
                UserName = user.UserName,
                Gender = user.Gender,
                Age = user.DateOfBirth.CalculateAge(),
                ZodiacSign = user.ZodiacSign,
                Created = user.Created,
                LastActive = user.LastActive,
                City = user.City,
                Country = user.Country,
                Growth = user.Growth,
                EyeColor = user.EyeColor,
                HairColor = user.HairColor,
                MartialStatus = user.MartialStatus,
                Education = user.Education,
                Profession = user.Profession,
                Children = user.Children,
                Languages = user.Languages,
                Motto = user.Motto,
                Description = user.Description,
                Personality = user.Personality,
                LookingFor = user.LookingFor,
                Interests = user.Interests,
                FreeTime = user.FreeTime,
                Sport = user.Sport,
                Movies = user.Movies,
                Music = user.Music,
                ILike = user.ILike,
                IDoNotLike = user.IDoNotLike,
                MakesMeLaugh = user.MakesMeLaugh,
                ItFeelsBestIn = user.ItFeelsBestIn,
                FriendsWouldDescribeMe = user.FriendsWouldDescribeMe,
                Photos = user.Photos?.Select(photo => photo.ToDetailedDto()).ToList(),
                PhotoUrl = user.Photos?.FirstOrDefault(photo => photo.IsMain)?.Url
            };
        }

        public static User ToUser(this UserForRegisterDto dto)
        {
            if (dto == null)
                return null;

            return new User
            {
                UserName = dto.UserName,
                Gender = dto.Gender,
                DateOfBirth = dto.DateOfBirth,
                ZodiacSign = dto.ZodiacSign,
                Created = dto.Created,
                LastActive = dto.LastActive,
                City = dto.City,
                Country = dto.Country
            };
        }

        public static void ApplyTo(this UserForUpdateDto dto, User user)
        {
            if (dto == null || user == null)
                return;

            user.City = dto.City;
            user.Country = dto.Country;
            user.Growth = dto.Growth;
            user.EyeColor = dto.EyeColor;
            user.HairColor = dto.HairColor;
            user.MartialStatus = dto.MartialStatus;
            user.Education = dto.Education;
            user.Profession = dto.Profession;
            user.Children = dto.Children;
            user.Languages = dto.Languages;
            user.Motto = dto.Motto;
            user.Description = dto.Description;
            user.Personality = dto.Personality;
            user.LookingFor = dto.LookingFor;
            user.Interests = dto.Interests;
            user.FreeTime = dto.FreeTime;
            user.Sport = dto.Sport;
            user.Movies = dto.Movies;
            user.Music = dto.Music;
            user.ILike = dto.ILike;
            user.IDoNotLike = dto.IDoNotLike;
            user.MakesMeLaugh = dto.MakesMeLaugh;
            user.ItFeelsBestIn = dto.ItFeelsBestIn;
            user.FriendsWouldDescribeMe = dto.FriendsWouldDescribeMe;
        }

        public static Photo ToPhoto(this PhotoForCreationDto dto)
        {
            if (dto == null)
                return null;

            return new Photo
            {
                Url = dto.Url,
                Description = dto.Description,
                DateAdded = dto.DateAdded,
                CloudinaryId = dto.CloudinaryId
            };
        }

        public static PhotoForReturnDto ToPhotoForReturnDto(this Photo photo)
        {
            if (photo == null)
                return null;

            return new PhotoForReturnDto
            {
                Id = photo.Id,
                Url = photo.Url,
                Description = photo.Description,
                DateAdded = photo.DateAdded,
                IsMain = photo.IsMain,
                CloudinaryId = photo.CloudinaryId
            };
        }

        public static PhotosForDetailedDto ToDetailedDto(this Photo photo)
        {
            if (photo == null)
                return null;

            return new PhotosForDetailedDto
            {
                Id = photo.Id,
                Url = photo.Url,
                Description = photo.Description,
                DateAdded = photo.DateAdded,
                IsMain = photo.IsMain
            };
        }

        public static Message ToMessage(this MessageForCreationDto dto)
        {
            if (dto == null)
                return null;

            return new Message
            {
                SenderId = dto.SenderId,
                RecipientId = dto.RecipientId,
                Content = dto.Content,
                DateSend = dto.DateSend
            };
        }

        public static MessageToReturnDto ToMessageToReturnDto(this Message message)
        {
            if (message == null)
                return null;

            return new MessageToReturnDto
            {
                Id = message.Id,
                SenderId = message.SenderId,
                SenderUserName = message.Sender?.UserName,
                SenderPhotoUrl = message.Sender?.Photos?.FirstOrDefault(photo => photo.IsMain)?.Url,
                RecipientId = message.RecipientId,
                RecipientUserName = message.Recipient?.UserName,
                RecipientPhotoUrl = message.Recipient?.Photos?.FirstOrDefault(photo => photo.IsMain)?.Url,
                Content = message.Content,
                IsRead = message.IsRead,
                DateRead = message.DateRead,
                DateSend = message.DateSend,
                SenderDeleted = message.SenderDeleted,
                RecipientDeleted = message.RecipientDeleted
            };
        }

        public static IEnumerable<MessageToReturnDto> ToMessageToReturnDtos(this IEnumerable<Message> messages)
        {
            return messages?.Select(message => message.ToMessageToReturnDto());
        }
    }
}
