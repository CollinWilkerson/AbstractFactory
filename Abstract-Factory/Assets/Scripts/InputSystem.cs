using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class InputSystem : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI flavor;
    [SerializeField] Image cover;
    [SerializeField] TMP_Dropdown genreDropdown;

    GameType gameType = GameType.none;
    AbstractAbstractFactory factoryFactory;
    int inde = -1;
    AbstractFactory factory;

    public void OnTypeChange()
    {
        switch (genreDropdown.value)
        {
            case 0:
                return;
            case 1:
                gameType = GameType.Shooter;
                break;
            case 2:
                gameType = GameType.RPG;
                break;
            default:
                gameType = GameType.Platformer;
                break;
        }
        CheckDisplay();
    }

    public void OnSelectFactoryFactory(int type)
    {
        switch (type)
        {
            case 0:
                factoryFactory = new OldFactoryFactory();
                break;
            case 1:
                factoryFactory = new NewFactoryFactory();
                break;
        }
        CheckDisplay();
    }

    public void OnSelectFactory(int type)
    {
        inde = type;
        CheckDisplay();
    }

    private void CheckDisplay()
    {
        if (factoryFactory == null || inde == -1)
        {
            return;
        }
        if(inde == 1)
        {
            factory = factoryFactory.SelectIndeFactory();
            DisplayGame();
            return;
        }
        factory = factoryFactory.SelectAAAFactory();
        DisplayGame();
    }

    private void DisplayGame()
    {

        if (gameType == GameType.Shooter)
        {
            IShooter shooter = factory.SelectShooter();
            cover.sprite = shooter.GetCover();
            flavor.text = shooter.GetBestGun();
            return;
        }
        if (gameType == GameType.RPG)
        {
            IRPG rpg = factory.SelectRPG();
            cover.sprite = rpg.GetCover();
            flavor.text = rpg.GetBestCharacter();
            return;
        }
        if (gameType == GameType.Platformer)
        {
            IPlatformer platformer = factory.SelectPlatformer();
            cover.sprite = platformer.GetCover();
            flavor.text = platformer.GetBestLevel();
            return;
        }
    }
}
