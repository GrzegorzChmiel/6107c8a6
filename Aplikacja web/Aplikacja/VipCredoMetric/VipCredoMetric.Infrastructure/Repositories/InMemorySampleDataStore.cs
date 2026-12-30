using VipCredoMetric.Application.Interfaces;
using VipCredoMetric.Domain.Models;

namespace VipCredoMetric.Infrastructure.Repositories;

public class InMemorySampleDataStore : ISampleDataStore
{
   public InMemorySampleDataStore()
   {
      Companies = SampleDataFactory.CreateCompanies(10);
      Participants = Companies.SelectMany(static c => c.Participants).ToList();
      Persons = Participants
         .Select(static p => p.Person)
         .DistinctBy(static p => p.Id)
         .ToList();
      Addresses = Companies.SelectMany(static c => c.Addresses)
         .Concat(Persons.SelectMany(static p => p.Addresses))
         .ToList();
   }

   public IReadOnlyList<Company> Companies { get; }
   public IReadOnlyList<Person> Persons { get; }
   public IReadOnlyList<Participant> Participants { get; }
   public IReadOnlyList<Address> Addresses { get; }
}

internal static class SampleDataFactory
{
   private static readonly CompanyLegalFormType[] LegalForms =
   [
      CompanyLegalFormType.CivilLawPartnership,
      CompanyLegalFormType.RegisteredPartnership,
      CompanyLegalFormType.ProfessionalPartnership,
      CompanyLegalFormType.LimitedPartnership,
      CompanyLegalFormType.LimitedJointStockPartnership,
      CompanyLegalFormType.LimitedLiabilityCompany,
      CompanyLegalFormType.SimpleJointStockCompany,
      CompanyLegalFormType.JointStockCompany
   ];

   private static readonly (ParticipantRoleType Role, decimal Share)[][] OwnershipStructures =
   [
      [(ParticipantRoleType.Owner, 80m), (ParticipantRoleType.StrategicPartner, 20m)],
      [(ParticipantRoleType.CoOwner, 50m), (ParticipantRoleType.CoOwner, 50m)],
      [(ParticipantRoleType.MajorityPartner, 70m), (ParticipantRoleType.MinorityPartner, 30m)],
      [(ParticipantRoleType.MajorityPartner, 60m), (ParticipantRoleType.StrategicPartner, 40m)],
      [(ParticipantRoleType.Owner, 60m), (ParticipantRoleType.CoOwner, 40m)]
   ];

   private static readonly string[] MaleFirstNames = ["Jan", "Piotr", "Krzysztof", "Tomasz"];
   private static readonly string[] FemaleFirstNames = ["Anna", "Maria", "Agnieszka", "Katarzyna"];
   private static readonly string[] MaleLastNames = ["Nowak", "Kowalski", "Wiśniewski", "Wójcik", "Kamiński", "Lewandowski", "Zieliński", "Szymański"];
   private static readonly string[] FemaleLastNames = ["Nowak", "Kowalska", "Wiśniewska", "Wójcik", "Kamińska", "Lewandowska", "Zielińska", "Szymańska"];
   private static readonly int[] PeselWeights = [1, 3, 7, 9, 1, 3, 7, 9, 1, 3];
   private static readonly int[] NipWeights = [6, 5, 7, 2, 3, 4, 5, 6, 7];
   private static readonly int[] RegonWeights = [8, 9, 2, 3, 4, 5, 6, 7];
   private static readonly string[] Streets = ["Długa", "Krótka", "Słoneczna", "Leśna", "Polna", "Szkolna", "Lipowa", "Ogrodowa"];
   private static readonly string[] Cities = ["Warszawa", "Kraków", "Wrocław", "Poznań", "Gdańsk", "Łódź", "Katowice", "Lublin"];

   public static List<Company> CreateCompanies(int count)
   {
      var now = DateTimeOffset.UtcNow;
      var companies = new List<Company>(count);

      for (var i = 0; i < count; i++)
      {
         var companyId = Guid.NewGuid();
         var company = new Company
         {
            Id = companyId,
            CreatedAt = now,
            ModifiedAt = now,
            CreatedBySid = "SYSTEM",
            ModifiedBySid = "SYSTEM",
            Name = $"VipCredo Firma {i + 1}",
            LegalForm = LegalForms[i % LegalForms.Length],
            Nip = GenerateNip(i),
            Regon = GenerateRegon(i),
            BusinessStartDate = new DateOnly(2010 + (i % 10), (i % 12) + 1, ((i * 2) % 28) + 1),
            PkdCode = $"62.{(i % 4) + 1:D2}Z"
         };

         company.Addresses.Add(CreateCompanyAddress(company, i, true));
         company.Addresses.Add(CreateCompanyAddress(company, i, false));

         var ownerOne = CreatePerson(i * 4);
         var ownerTwo = CreatePerson(i * 4 + 1);
         var guarantorOne = CreatePerson(i * 4 + 2);
         var guarantorTwo = CreatePerson(i * 4 + 3);

         var ownership = OwnershipStructures[i % OwnershipStructures.Length];

         company.Participants.Add(CreateParticipant(company, ownerOne, ownership[0].Role, ownership[0].Share, i, 0));
         company.Participants.Add(CreateParticipant(company, ownerTwo, ownership[1].Role, ownership[1].Share, i, 1));
         company.Participants.Add(CreateParticipant(company, guarantorOne, ParticipantRoleType.Guarantor, 0m, i, 2));
         company.Participants.Add(CreateParticipant(company, guarantorTwo, ParticipantRoleType.Guarantor, 0m, i, 3));

         company.FinancialData = CreateFinancialData(company, i, now);

         companies.Add(company);
      }

      return companies;
   }

   private static Address CreateCompanyAddress(Company company, int index, bool isMain)
   {
      return new Address
      {
         Id = Guid.NewGuid(),
         CreatedAt = company.CreatedAt,
         ModifiedAt = company.ModifiedAt,
         CreatedBySid = company.CreatedBySid,
         ModifiedBySid = company.ModifiedBySid,
         Country = "Polska",
         City = Cities[index % Cities.Length],
         PostalCode = $"{(index % 90) + 10:00}-{(index * 7) % 900 + 100:000}",
         Street = Streets[(index + (isMain ? 0 : 1)) % Streets.Length],
         HouseNumber = $"{(index % 60) + 1}",
         ApartmentNumber = $"{(index % 20) + 1}",
         IsPrimary = isMain,
         AddressType = isMain ? AddressType.Main : AddressType.Correspondence,
         CompanyId = company.Id,
         Company = company,
         PersonId = null,
         Person = null
      };
   }

   private static Person CreatePerson(int seed)
   {
      var now = DateTimeOffset.UtcNow;
      var gender = seed % 2 == 0 ? GenderType.Male : GenderType.Female;
      var firstNames = gender == GenderType.Male ? MaleFirstNames : FemaleFirstNames;
      var lastNames = gender == GenderType.Male ? MaleLastNames : FemaleLastNames;
      // Full names stay unique for the first 32 persons of each gender.
      var nameIndex = seed / 2;
      var birthDate = new DateOnly(1975 + (seed % 25), ((seed + 3) % 12) + 1, ((seed + 10) % 28) + 1);
      var person = new Person
      {
         Id = Guid.NewGuid(),
         CreatedAt = now,
         ModifiedAt = now,
         CreatedBySid = "SYSTEM",
         ModifiedBySid = "SYSTEM",
         FirstName = firstNames[nameIndex % firstNames.Length],
         LastName = lastNames[(nameIndex + (nameIndex / firstNames.Length)) % lastNames.Length],
         BirthDate = birthDate,
         Gender = gender,
         PeselNumber = GeneratePesel(seed, birthDate, gender),
         IdentityCardNumber = $"ABC{seed + 100000}",
         EmailAddress = $"osoba{seed + 1}@vipcredo.local",
         PhoneNumber = $"+48500{(seed + 100000):000000}"
      };

      person.Addresses.Add(CreatePersonAddress(person, seed, true));
      person.Addresses.Add(CreatePersonAddress(person, seed, false));

      return person;
   }

   private static Address CreatePersonAddress(Person person, int seed, bool isMain)
   {
      return new Address
      {
         Id = Guid.NewGuid(),
         CreatedAt = person.CreatedAt,
         ModifiedAt = person.ModifiedAt,
         CreatedBySid = person.CreatedBySid,
         ModifiedBySid = person.ModifiedBySid,
         Country = "Polska",
         City = Cities[(seed + 1) % Cities.Length],
         PostalCode = $"{(seed % 90) + 10:00}-{(seed * 5) % 900 + 100:000}",
         Street = Streets[(seed + (isMain ? 2 : 3)) % Streets.Length],
         HouseNumber = $"{(seed % 50) + 1}",
         ApartmentNumber = $"{(seed % 25) + 1}",
         IsPrimary = isMain,
         AddressType = isMain ? AddressType.Main : AddressType.Other,
         PersonId = person.Id,
         Person = person,
         CompanyId = null,
         Company = null
      };
   }

   private static Participant CreateParticipant(
      Company company,
      Person person,
      ParticipantRoleType role,
      decimal ownershipPercentage,
      int companyIndex,
      int participantIndex)
   {
      var now = DateTimeOffset.UtcNow;
      var participant = new Participant
      {
         Id = Guid.NewGuid(),
         CreatedAt = now,
         ModifiedAt = now,
         CreatedBySid = "SYSTEM",
         ModifiedBySid = "SYSTEM",
         ParticipationType = role,
         CompanyId = company.Id,
         Company = company,
         PersonId = person.Id,
         Person = person,
         OwnershipPercentage = ownershipPercentage,
         RoleExperienceYears = 2 + ((companyIndex + participantIndex) % 20),
         FromDate = new DateOnly(2012 + (companyIndex % 10), ((participantIndex + 1) % 12) + 1, ((companyIndex + 5) % 28) + 1),
         ToDate = null
      };

      person.Participants.Add(participant);

      return participant;
   }

   private static FinancialData CreateFinancialData(Company company, int index, DateTimeOffset now)
   {
      return new FinancialData
      {
         Id = Guid.NewGuid(),
         CreatedAt = now,
         ModifiedAt = now,
         CreatedBySid = "SYSTEM",
         ModifiedBySid = "SYSTEM",
         AnnualRevenue = 1_000_000m + (index * 125_000m),
         AnnualProfitOrLoss = 120_000m + (index * 7_500m),
         DebtAmount = 250_000m + (index * 20_000m),
         EmployeeCount = 20 + (index * 3),
         CompanyId = company.Id,
         Company = company
      };
   }

   private static string GeneratePesel(int seed, DateOnly birthDate, GenderType gender)
   {
      var month = birthDate.Year >= 2000 ? birthDate.Month + 20 : birthDate.Month;
      var genderDigit = ((seed % 5) * 2) + (gender == GenderType.Male ? 1 : 0);
      var digits = $"{birthDate.Year % 100:00}{month:00}{birthDate.Day:00}{seed % 1000:000}{genderDigit}";
      var checkDigit = (10 - (WeightedSum(digits, PeselWeights) % 10)) % 10;

      return $"{digits}{checkDigit}";
   }

   private static string GenerateNip(int index)
   {
      var number = 521_000_000 + (index * 10);

      // A remainder of 10 has no check digit, so such a number cannot be a NIP.
      while (WeightedSum($"{number}", NipWeights) % 11 == 10)
      {
         number++;
      }

      return $"{number}{WeightedSum($"{number}", NipWeights) % 11}";
   }

   private static string GenerateRegon(int index)
   {
      var digits = $"14{index:000000}";
      var checkDigit = WeightedSum(digits, RegonWeights) % 11 % 10;

      return $"{digits}{checkDigit}";
   }

   private static int WeightedSum(string digits, int[] weights)
   {
      return weights.Select((weight, i) => weight * (digits[i] - '0')).Sum();
   }
}
