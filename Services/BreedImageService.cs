using EthiDog.Api.Data;

namespace EthiDog.Api.Services;

public class BreedImageService
{
    private readonly AppDbContext _appDbContext;

    public BreedImageService(
        AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }
    
    
}