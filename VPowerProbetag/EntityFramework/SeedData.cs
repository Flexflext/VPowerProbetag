using Microsoft.EntityFrameworkCore;
using VPowerProbetag.EntityFramework.Entities;
using VPowerProbetag.Enums;

namespace VPowerProbetag.EntityFramework
{
    public class SeedData
    {
        public static List<User> Users()
        {
            return
            [
                new() { Login = "admin", PasswordHash = "AQAAAAIAAYagAAAAEANmCVvdX1u2kWrf0vGDGANBP3H5agQ4nt+Da4BNOjNbInsdwP31CFyUhxOpf6HvKA==" } //PW: test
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

            return entities;
        }

    }
}
