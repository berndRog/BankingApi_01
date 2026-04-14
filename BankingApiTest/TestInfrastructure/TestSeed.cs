using BankingApi._2_Core.BuildingBlocks._1_Ports.Outbound;
using BankingApi._2_Core.BuildingBlocks._3_Domain.ValueObjects;
using BankingApi._2_Core.Customers._3_Domain.Entities;
using BankingApi._3_Infrastructure._2_Persistence;
using BankingApiTest._3_Infrastructure._5_Utils;
namespace BankingApiTest.TestInfrastructure;

public sealed class TestSeed {
   private DateTimeOffset _utcNow;
   private IClock _clock;
   private Seed _seed;
   
   public IClock Clock => _clock;

   public TestSeed() {
      _utcNow = DateTimeOffset.Parse("2025-01-01T00:00:00Z");
      _clock = new FakeClock(_utcNow);
      _seed = new Seed(_clock);
   }
   
   public string Employee2Id => _seed.Employee2Id;
   
   #region -------------- Test Addresses (Value Objects) -------------------------------------
   public AddressVo Address1Vo => _seed.Address1Vo;
   public AddressVo Address2Vo => _seed.Address2Vo;
   public AddressVo Address3Vo => _seed.Address3Vo;
   public AddressVo Address4Vo => _seed.Address4Vo;
   public AddressVo Address5Vo => _seed.Address5Vo;
   #endregion

   #region -------------- Test Customers (Enities) -------------------------------------------
   public Customer Customer1() => _seed.Customer1();
   public Customer Customer2() => _seed.Customer2();
   public Customer Customer3() => _seed.Customer3();
   public Customer Customer4() => _seed.Customer4();
   public Customer Customer5() => _seed.Customer5();
   public Customer Customer6() => _seed.Customer6();
   
   public Customer CustomerRegister() => _seed.CustomerRegister();

   public IReadOnlyList<Customer> Customers => [
      Customer1(), Customer2(), Customer3(), Customer4(), Customer5(), Customer6()
   ];
   #endregion
   
}