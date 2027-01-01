using EthiDog.Api.Data;
using EthiDog.Api.Dtos.Questions;
using EthiDog.Api.Models;

namespace EthiDog.Api.Services;

public class OptionService
{
    private readonly AppDbContext _appDbContext;

    public OptionService(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }
}