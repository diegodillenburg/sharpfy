using System;

class Program
{
    static void Main()
    {
        Sharpfy.Run("has_permission_checks_flag", () =>
        {
            var perm = Permission.Read | Permission.Write;

            Sharpfy.AssertTrue(EnumOps.HasPermission(perm, Permission.Read), "has read");
            Sharpfy.AssertTrue(EnumOps.HasPermission(perm, Permission.Write), "has write");
            Sharpfy.AssertFalse(EnumOps.HasPermission(perm, Permission.Execute), "does not have execute");
        });

        Sharpfy.Run("add_permission", () =>
        {
            var perm = Permission.Read;

            var result = EnumOps.AddPermission(perm, Permission.Write);

            Sharpfy.AssertTrue(EnumOps.HasPermission(result, Permission.Read), "still has read");
            Sharpfy.AssertTrue(EnumOps.HasPermission(result, Permission.Write), "now has write");
        });

        Sharpfy.Run("remove_permission", () =>
        {
            var perm = Permission.Admin;

            var result = EnumOps.RemovePermission(perm, Permission.Execute);

            Sharpfy.AssertTrue(EnumOps.HasPermission(result, Permission.Read), "still has read");
            Sharpfy.AssertTrue(EnumOps.HasPermission(result, Permission.Write), "still has write");
            Sharpfy.AssertFalse(EnumOps.HasPermission(result, Permission.Execute), "execute removed");
        });

        Sharpfy.Run("admin_has_all_permissions", () =>
        {
            Sharpfy.AssertTrue(EnumOps.HasPermission(Permission.Admin, Permission.Read), "admin has read");
            Sharpfy.AssertTrue(EnumOps.HasPermission(Permission.Admin, Permission.Write), "admin has write");
            Sharpfy.AssertTrue(EnumOps.HasPermission(Permission.Admin, Permission.Execute), "admin has execute");
        });

        Sharpfy.Run("none_has_no_permissions", () =>
        {
            Sharpfy.AssertFalse(EnumOps.HasPermission(Permission.None, Permission.Read), "none has no read");
            Sharpfy.AssertFalse(EnumOps.HasPermission(Permission.None, Permission.Write), "none has no write");
            Sharpfy.AssertFalse(EnumOps.HasPermission(Permission.None, Permission.Execute), "none has no execute");
        });

        Sharpfy.Run("season_next_cycles", () =>
        {
            Sharpfy.AssertEq(EnumOps.Next(Season.Spring), Season.Summer, "spring -> summer");
            Sharpfy.AssertEq(EnumOps.Next(Season.Summer), Season.Autumn, "summer -> autumn");
            Sharpfy.AssertEq(EnumOps.Next(Season.Autumn), Season.Winter, "autumn -> winter");
            Sharpfy.AssertEq(EnumOps.Next(Season.Winter), Season.Spring, "winter -> spring");
        });

        Sharpfy.Run("season_to_string", () =>
        {
            Sharpfy.AssertEq(EnumOps.SeasonToString(Season.Spring), "Spring", "spring display name");
            Sharpfy.AssertEq(EnumOps.SeasonToString(Season.Autumn), "Autumn", "autumn display name");
        });

        Sharpfy.Report();
    }
}
