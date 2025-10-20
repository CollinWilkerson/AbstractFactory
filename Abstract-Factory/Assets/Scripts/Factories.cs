using UnityEngine;

public interface AbstractAbstractFactory
{
    public AbstractFactory SelectAAAFactory();
    public AbstractFactory SelectIndeFactory();
}


public interface AbstractFactory
{
    public IShooter SelectShooter();
    public IRPG SelectRPG();
    public IPlatformer SelectPlatformer();
}

public class OldFactoryFactory: AbstractAbstractFactory
{
    public AbstractFactory SelectAAAFactory()
    {
        return new OldAAAFactory();
    }
    public AbstractFactory SelectIndeFactory()
    {
        return new OldIndeFactory();
    }
}

public class NewFactoryFactory : AbstractAbstractFactory
{
    public AbstractFactory SelectAAAFactory()
    {
        return new NewAAAFactory();
    }
    public AbstractFactory SelectIndeFactory()
    {
        return new NewIndeFactory();
    }
}
public class NewIndeFactory: AbstractFactory
{
    public IShooter SelectShooter()
    {
        return new Ultrakill();
    }
    public IRPG SelectRPG()
    {
        return new Deltarune();
    }
    public IPlatformer SelectPlatformer()
    {
        return new Celeste();
    }
}

public class OldIndeFactory: AbstractFactory
{
    public IShooter SelectShooter()
    {
        return new Touhou();
    }
    public IRPG SelectRPG()
    {
        return new YumeNikki();
    }
    public IPlatformer SelectPlatformer()
    {
        return new CaveStory();
    }
}

public class NewAAAFactory: AbstractFactory
{
    public IShooter SelectShooter()
    {
        return new Titanfall();
    }
    public IRPG SelectRPG()
    {
        return new ClaireObscure();
    }
    public IPlatformer SelectPlatformer()
    {
        return new Ratchet();
    }
}

public class OldAAAFactory : AbstractFactory
{
    public IShooter SelectShooter()
    {
        return new Doom();
    }
    public IRPG SelectRPG()
    {
        return new FinalFantasyVI();
    }
    public IPlatformer SelectPlatformer()
    {
        return new Sonic2();
    }
}
