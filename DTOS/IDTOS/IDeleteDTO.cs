namespace OrderProducts.DTOS.IDTOS
{
    public interface IDeleteDTO<T> : IDTO<T> where T : BaseModel
    {
        public int Id { get; set; }
    }
}
