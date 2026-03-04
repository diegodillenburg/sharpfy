using System;

[Flags]
public enum Permission
{
    None    = 0,
    Read    = 1,
    Write   = 2,
    Execute = 4,
    Admin   = Read | Write | Execute
}

public enum Season
{
    Spring,
    Summer,
    Autumn,
    Winter
}

public static class EnumOps
{
    // TODO: Return true if p contains the specified flag.
    public static bool HasPermission(Permission p, Permission flag)
    {
        throw new NotImplementedException();
    }

    // TODO: Return p with the specified flag added.
    public static Permission AddPermission(Permission p, Permission flag)
    {
        throw new NotImplementedException();
    }

    // TODO: Return p with the specified flag removed.
    public static Permission RemovePermission(Permission p, Permission flag)
    {
        throw new NotImplementedException();
    }

    // TODO: Return the next season (Winter wraps to Spring).
    public static Season Next(Season s)
    {
        throw new NotImplementedException();
    }

    // TODO: Return the pretty display name of the season.
    public static string SeasonToString(Season s)
    {
        throw new NotImplementedException();
    }
}
