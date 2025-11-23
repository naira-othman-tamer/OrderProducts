namespace OrderProducts.DTOS.IDTOS
{
    public interface IUpdateDTO<T> : IDTO<T> where T : BaseModel
    {
        public int ID { get; set; }
    }
}
