namespace OrderProducts.DTOS.IDTOS
{
    public interface IGetByIdWithTracking<T> : IDTO<T> where T : BaseModel
    {
    }
}
