using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace AssetTrack.Data;
public enum DeviceStatus { Available, Assigned, InRepair, Retired }
public class Device {
 public int Id {get;set;}
 [Required,StringLength(100)] public string Name {get;set;}="";
 [Required,StringLength(50)] public string AssetTag {get;set;}="";
 [Required,StringLength(50)] public string Category {get;set;}="";
 [StringLength(80)] public string Brand {get;set;}="";
 [StringLength(80)] public string Model {get;set;}="";
 [StringLength(100)] public string SerialNumber {get;set;}="";
 public DateTime PurchaseDate {get;set;}=DateTime.Today;
 public DateTime? WarrantyExpiration {get;set;}
 public DeviceStatus Status {get;set;}
 [StringLength(500)] public string Notes {get;set;}="";
}
public class Employee {
 public int Id {get;set;}
 [Required,StringLength(100)] public string FullName {get;set;}="";
 [Required,EmailAddress,StringLength(150)] public string Email {get;set;}="";
 [Required,StringLength(80)] public string Department {get;set;}="";
 public bool IsActive {get;set;}=true;
}
public class Assignment {
 public int Id {get;set;}
 public int DeviceId {get;set;}
 public Device Device {get;set;}=null!;
 public int EmployeeId {get;set;}
 public Employee Employee {get;set;}=null!;
 public DateTime AssignedOn {get;set;}=DateTime.UtcNow;
 public DateTime? ReturnedOn {get;set;}
 [StringLength(500)] public string Notes {get;set;}="";
}
public class AppDb(DbContextOptions<AppDb> options):IdentityDbContext<IdentityUser>(options) {
 public DbSet<Device> Devices=>Set<Device>(); public DbSet<Employee> Employees=>Set<Employee>(); public DbSet<Assignment> Assignments=>Set<Assignment>();
 protected override void OnModelCreating(ModelBuilder b){base.OnModelCreating(b); b.Entity<Device>().HasIndex(x=>x.AssetTag).IsUnique(); b.Entity<Assignment>().HasIndex(x=>x.DeviceId).IsUnique().HasFilter("ReturnedOn IS NULL"); b.Entity<Assignment>().HasOne(x=>x.Device).WithMany().OnDelete(DeleteBehavior.Restrict); b.Entity<Assignment>().HasOne(x=>x.Employee).WithMany().OnDelete(DeleteBehavior.Restrict);}
}
