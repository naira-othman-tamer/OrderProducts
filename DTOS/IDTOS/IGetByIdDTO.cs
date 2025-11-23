namespace OrderProducts.DTOS.IDTOS
{
    public interface IGetByIdDTO<T> : IDTO<T> where T : BaseModel
    {
    }
}
