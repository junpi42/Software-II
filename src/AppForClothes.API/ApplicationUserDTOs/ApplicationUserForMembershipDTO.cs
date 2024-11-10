namespace AppForClothes.API.ProductDTOs
{
    public class ApplicationUserForMembershipDTO
    {


        //you have to change the signature to add the Category an ad variables TODO without def
        public ApplicationUserForMembershipDTO(int id, string name)
        {
            Id = id;
            Name = name;
            
        }

        public int Id { get; set; }

        [StringLength(50, ErrorMessage = "Name can not be longer than 50 characters.")]
        public string Name { get; set; }

       
    }
}
