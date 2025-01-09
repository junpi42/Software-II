using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AppForClothes.API.ApplicatonUserDTOs  
{
    public class ApplicationUserForMembershipDTO
    {


        //you have to change the signature to add the Category an ad variables TODO without def
        public ApplicationUserForMembershipDTO(string id, string name, string surname, string email, string membershipName)
        {
            Id = id;
            Name = name;
            Surname = surname;
            Email = email;
            MembershipName = membershipName;

        }

        public string Id { get; set; }


        public string Name { get; set; }

        public string Surname { get; set; }
        public string Email { get; set; }
        public string MembershipName { get; set; }


    }
}