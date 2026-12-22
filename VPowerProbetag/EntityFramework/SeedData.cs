using Microsoft.EntityFrameworkCore;
using VPowerProbetag.EntityFramework.Entities;
using VPowerProbetag.Enums;

namespace VPowerProbetag.EntityFramework
{
    public class SeedData
    {
        // Passwort: test
        private const string TestPasswordHash = "AQAAAAIAAYagAAAAEANmCVvdX1u2kWrf0vGDGANBP3H5agQ4nt+Da4BNOjNbInsdwP31CFyUhxOpf6HvKA==";

        public static List<User> Users()
        {
            return
            [
                new() { Login = "admin", PasswordHash = TestPasswordHash },
                new() { Login = "creator", PasswordHash = TestPasswordHash },
                new() { Login = "editor", PasswordHash = TestPasswordHash },
                new() { Login = "viewer", PasswordHash = TestPasswordHash },
            ];
        }

        public static List<Role> Roles()
        {
            return
            [
                new() { RoleName = "Admin" }, 
                new() { RoleName = "Creator" }, 
                new() { RoleName = "Editor" },
                new() { RoleName = "Viewer" },
            ];
        }

        public static List<Right> Rights()
        {
            return
            [
                new() { RightName = "Admin Zugriff", Type = RightTypes.AdminAccess },
                new() { RightName = "Anlegen von Fahrzeugen", Type = RightTypes.CreateVehicle },
                new() { RightName = "Bearbeiten von Fahrzeugen", Type = RightTypes.EditVehicle },
                new() { RightName = "Ansehen von Fahrzeugen" , Type = RightTypes.ViewVehicle},
                new() { RightName = "Löschen von Fahrzeugen", Type = RightTypes.DeleteVehicle },
            ];
        }

        public static List<RoleToRight> RoleToRights(
                IReadOnlyDictionary<string, int> roleIds,
                IReadOnlyDictionary<RightTypes, int> rightIds)
        {
            List<RoleToRight> entities = [];

            entities.Add(new RoleToRight { RoleId = roleIds["Creator"], RightId = rightIds[RightTypes.CreateVehicle] });
            entities.Add(new RoleToRight { RoleId = roleIds["Creator"], RightId = rightIds[RightTypes.EditVehicle] });
            entities.Add(new RoleToRight { RoleId = roleIds["Creator"], RightId = rightIds[RightTypes.ViewVehicle] });
            entities.Add(new RoleToRight { RoleId = roleIds["Creator"], RightId = rightIds[RightTypes.DeleteVehicle] });

            entities.Add(new RoleToRight { RoleId = roleIds["Editor"], RightId = rightIds[RightTypes.EditVehicle] });
            entities.Add(new RoleToRight { RoleId = roleIds["Editor"], RightId = rightIds[RightTypes.ViewVehicle] });

            entities.Add(new RoleToRight { RoleId = roleIds["Viewer"], RightId = rightIds[RightTypes.ViewVehicle] });

            entities.Add(new RoleToRight { RoleId = roleIds["Admin"], RightId = rightIds[RightTypes.AdminAccess] });

            return entities;
        }

        public static List<UserToRole> UserToRoles(
                IReadOnlyDictionary<string, int> roleIds,
                IReadOnlyDictionary<string, int> userIds)
        {
            List<UserToRole> entities = [];

            entities.Add(new UserToRole { RoleId = roleIds["Creator"], UserId = userIds["admin"] });
            entities.Add(new UserToRole { RoleId = roleIds["Admin"], UserId = userIds["admin"] });

            entities.Add(new UserToRole { RoleId = roleIds["Creator"], UserId = userIds["creator"] });
            entities.Add(new UserToRole { RoleId = roleIds["Editor"], UserId = userIds["editor"] });
            entities.Add(new UserToRole { RoleId = roleIds["Viewer"], UserId = userIds["viewer"] });

            return entities;
        }

        public static List<VehicleData> Vehicles()
        {
            return
            [
                new()
                {
                    LicensePlate = "DU-VP 101", Vin = "WVWZZZDEM00000001", Owner = "Musterbau GmbH",
                    Manufacturer = "Volkswagen", Model = "Golf", TypeDesignation = "AU", ManufacturerCode = "0603", TypeCode = "BPW",
                    FirstRegistration = new DateTime(2019, 4, 11), InspectionValidUntil = EndOfMonth(-2)
                },
                new()
                {
                    LicensePlate = "DU-VP 102", Vin = "WVWZZZDEM00000002", Owner = "Musterbau GmbH",
                    Manufacturer = "Volkswagen", Model = "Passat Variant", TypeDesignation = "3C", ManufacturerCode = "0603", TypeCode = "BUX",
                    FirstRegistration = new DateTime(2021, 9, 3), InspectionValidUntil = EndOfMonth(0)
                },
                new()
                {
                    LicensePlate = "E-FT 220", Vin = "WBAZZZDEM00000003", Owner = "Beispiel Logistik GmbH",
                    Manufacturer = "BMW", Model = "320d Touring", TypeDesignation = "G3K", ManufacturerCode = "0005", TypeCode = "DBK",
                    FirstRegistration = new DateTime(2020, 6, 22), InspectionValidUntil = EndOfMonth(1)
                },
                new()
                {
                    LicensePlate = "KR-LG 45", Vin = "WDBZZZDEM00000004", Owner = "Beispiel Logistik GmbH",
                    Manufacturer = "Mercedes-Benz", Model = "Sprinter 316 CDI", TypeDesignation = "906", ManufacturerCode = "1313", TypeCode = "GYT",
                    FirstRegistration = new DateTime(2018, 2, 14), InspectionValidUntil = EndOfMonth(4)
                },
                new()
                {
                    LicensePlate = "OB-MM 7", Vin = "WAUZZZDEM00000005", Owner = "Max Mustermann",
                    Manufacturer = "Audi", Model = "A4 Avant", TypeDesignation = "B8", ManufacturerCode = "0588", TypeCode = "BKL",
                    FirstRegistration = new DateTime(2017, 11, 30), InspectionValidUntil = EndOfMonth(9)
                },
                new()
                {
                    LicensePlate = "BOT-E 36E", Vin = "5YJZZZDEM00000006", Owner = "Erika Mustermann",
                    Manufacturer = "Tesla", Model = "Model 3", TypeDesignation = "003", ManufacturerCode = "1480", TypeCode = "AAS",
                    FirstRegistration = new DateTime(2022, 3, 18), InspectionValidUntil = EndOfMonth(13)
                },
                new()
                {
                    LicensePlate = "D-HS 812", Vin = "WF0ZZZDEM00000007", Owner = "Handwerk Schmidt-Beispiel",
                    Manufacturer = "Ford", Model = "Transit Custom", TypeDesignation = "FAC", ManufacturerCode = "8566", TypeCode = "BGR",
                    FirstRegistration = new DateTime(2016, 8, 5), InspectionValidUntil = EndOfMonth(18)
                },
                new()
                {
                    LicensePlate = "MG-PK 330", Vin = "TMBZZZDEM00000008", Owner = "Pflegedienst Musterstadt",
                    Manufacturer = "Skoda", Model = "Octavia Combi", TypeDesignation = "NX", ManufacturerCode = "8004", TypeCode = "AVW",
                    FirstRegistration = new DateTime(2023, 5, 9), InspectionValidUntil = EndOfMonth(23)
                },
            ];
        }

        // Relativ zu heute, damit es immer abgelaufene, bald fällige und gültige HU-Termine gibt.
        private static DateTime EndOfMonth(int monthsFromNow)
        {
            var today = DateTime.Today;
            return new DateTime(today.Year, today.Month, 1).AddMonths(monthsFromNow + 1).AddDays(-1);
        }

    }
}
