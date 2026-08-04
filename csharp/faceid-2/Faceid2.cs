public class FacialFeatures
{
    public string EyeColor { get; }
    public decimal PhiltrumWidth { get; }

    public FacialFeatures(string eyeColor, decimal philtrumWidth)
    {
        EyeColor = eyeColor;
        PhiltrumWidth = philtrumWidth;
    }
    // TODO: implement equality and GetHashCode() methods

    public override int GetHashCode()
    {
        return HashCode.Combine(EyeColor, PhiltrumWidth);
    }
    
    public override bool Equals(object? obj)
    {
        if (obj is FacialFeatures other)
        {
            return EyeColor == other.EyeColor && PhiltrumWidth == other.PhiltrumWidth;
        }
        return false;
    }
}

public class Identity
{
    public string Email { get; }
    public FacialFeatures FacialFeatures { get; }

    public Identity(string email, FacialFeatures facialFeatures)
    {
        Email = email;
        FacialFeatures = facialFeatures;
    }
    // TODO: implement equality and GetHashCode() methods
    
    public override int GetHashCode()
    {
        return HashCode.Combine(Email, FacialFeatures.GetHashCode());
    }
    
    public override bool Equals(object? obj)
    {
        if (obj is Identity other)
        {
            return Email == other.Email && FacialFeatures.Equals(other.FacialFeatures);
        }
        return false;
    }
}

public class Authenticator
{
    private readonly HashSet<Identity> _db = [];
    
    public static bool AreSameFace(FacialFeatures faceA, FacialFeatures faceB)
    {
        return faceA.Equals(faceB);
    }

    public bool IsAdmin(Identity identity)
    {
        const string email = "admin@exerc.ism";
        var face = new FacialFeatures("green", 0.9m);
        return identity.Email is email && identity.FacialFeatures.Equals(face);
    }

    public bool Register(Identity identity)
    {
        return _db.Add(identity);
    }

    public bool IsRegistered(Identity identity)
    {
        return _db.Contains(identity);
    }

    public static bool AreSameObject(Identity identityA, Identity identityB)
    {
        return ReferenceEquals(identityA, identityB);
    }
}
