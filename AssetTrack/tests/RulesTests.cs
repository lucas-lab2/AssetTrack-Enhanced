using Xunit;
using AssetTrack.Data;
using AssetTrack.Services;
using System.Security.Claims;
public class RulesTests {
 [Fact] public void UserCannotWrite()=>Assert.Throws<InvalidOperationException>(()=>Inventory.RequireAdmin(new ClaimsPrincipal(new ClaimsIdentity(new[]{new Claim(ClaimTypes.Role,"User")},"test"))));
 [Fact] public void AdminCanWrite()=>Inventory.RequireAdmin(new ClaimsPrincipal(new ClaimsIdentity(new[]{new Claim(ClaimTypes.Role,"Admin")},"test")));
 [Fact] public void WarrantyCannotPrecedePurchase()=>Assert.Throws<InvalidOperationException>(()=>Inventory.CheckDevice(new Device{Name="Laptop",AssetTag="A1",Category="Laptop",WarrantyExpiration=DateTime.Today.AddDays(-1)}));
 [Fact] public void ValidDeviceAccepted()=>Inventory.CheckDevice(new Device{Name="Laptop",AssetTag="A1",Category="Laptop"});
}
