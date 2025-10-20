using UnityEngine;

//inde
public class Ultrakill : IShooter
{
    public string GetBestGun()
    {
        return "Best Gun: Coin toss + revolver";
    }
    public Sprite GetCover()
    {
        return Resources.Load<Sprite>("ultrakill");
    }

}
//AAA
public class Titanfall : IShooter
{

    public string GetBestGun()
    {
        return "best gun: EVA-8 extended mag";
    }
    public Sprite GetCover()
    {
        return Resources.Load<Sprite>("tf2");
    }
}
//inde
public class Deltarune : IRPG
{
    public string GetBestCharacter()
    {
        return "Best Character: Ralsaei";
    }
    public Sprite GetCover()
    {
        return Resources.Load<Sprite>("Deltarune");
    }

}
//AAA
public class ClaireObscure : IRPG
{
    public string GetBestCharacter()
    {
        return "Best Character: Monocco";
    }
    public Sprite GetCover()
    {
        return Resources.Load<Sprite>("expedition33");
    }
}
public class Celeste : IPlatformer
{
    public string GetBestLevel()
    {
        return "Best Level: Mirror Temple";
    }
    public Sprite GetCover()
    {
        return Resources.Load<Sprite>("celeste");
    }

}

//AAA
public class Ratchet : IPlatformer
{
    public string GetBestLevel()
    {
        return "Best Level: Savali";
    }
    public Sprite GetCover()
    {
        return Resources.Load<Sprite>("rnc");
    }

}

//OLD


//inde
public class CaveStory : IPlatformer
{
    public string GetBestLevel()
    {
        return "Best Level: The Outer Wall";
    }
    public Sprite GetCover()
    {
        return Resources.Load<Sprite>("cavestory");
    }

}

//inde
public class Touhou : IShooter
{
    public string GetBestGun()
    {
        return "Best \"Gun\": Bomb";
    }
    public Sprite GetCover()
    {
        return Resources.Load<Sprite>("touhou");
    }

}
//AAA
public class Doom : IShooter
{

    public string GetBestGun()
    {
        return "Best Gun: BFG 9000";
    }
    public Sprite GetCover()
    {
        return Resources.Load<Sprite>("doom");
    }
}
//inde
public class YumeNikki : IRPG
{
    public string GetBestCharacter()
    {
        return "Best Character: Uboa";
    }
    public Sprite GetCover()
    {
        return Resources.Load<Sprite>("yume");
    }

}
//AAA
public class FinalFantasyVI : IRPG
{
    public string GetBestCharacter()
    {
        return "Best Character: Terra Branford";
    }
    public Sprite GetCover()
    {
        return Resources.Load<Sprite>("ffvi");
    }
}
//AAA
public class Sonic2 : IPlatformer
{
    public string GetBestLevel()
    {
        return "Best Level: Chemical Plant";
    }
    public Sprite GetCover()
    {
        return Resources.Load<Sprite>("s2");
    }

}
