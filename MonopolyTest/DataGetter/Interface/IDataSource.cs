using MonopolyTest.Models;

namespace MonopolyTest.DataGetter.Interface
{
    public interface IDataSource
    {
        List<Wallet> GetWallets();
    }
}
