using Microsoft.EntityFrameworkCore;
using Plural_Health_Project_.DTO;
using Plural_Health_Project_.Entity;
using Plural_Health_Project_.Helpers;
using Plural_Health_Project_.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plural_Health_Test
{
   public class PatientServiceTests : BaseServiceTest
    {
        [Fact]
        public async Task CreatePatientAsync_Should_Create_Patient_And_Wallet()
        {
            // ARRANGE
            var context = CreateDbContext();

            // Seed a facility (required dependency)
            var facility = new Facility
            {
                Name = "Test Facility",
                Code = "TF001",
                IsActive = true
            };

            context.Facilities.Add(facility);
            await context.SaveChangesAsync();

            var service = new PatientService(context);

            var dto = new CreatePatientDto
            {
                FacilityId = facility.Id,
                PatientCode = "P001",
                FirstName = "John",
                LastName = "Doe",
                PhoneNumber = "08012345678",
                Email = "john@test.com"
            };

            // ACT
            var result = await service.CreatePatientAsync(dto);

            // ASSERT
            var patientInDb = await context.Patients
                .Include(p => p.Wallet)
                .FirstOrDefaultAsync();

            Assert.NotNull(patientInDb);
            Assert.Equal("P001", patientInDb.PatientCode);
            Assert.Equal("John", patientInDb.FirstName);
            Assert.NotNull(patientInDb.Wallet);
            Assert.Equal(0, patientInDb.Wallet.Balance);
            Assert.Equal("NGN", patientInDb.Wallet.Currency);
        }

        [Fact]
        public async Task CreatePatientAsync_Should_Throw_When_Facility_Does_Not_Exist()
        {
            var context = CreateDbContext();
            var service = new PatientService(context);

            var dto = new CreatePatientDto
            {
                FacilityId = 99,
                PatientCode = "P001"
            };

            await Assert.ThrowsAsync<ArgumentException>(() =>
                service.CreatePatientAsync(dto));
        }

     
    }
}
