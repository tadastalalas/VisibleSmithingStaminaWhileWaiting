using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.Core;
using TaleWorlds.Library;
using VisibleSmithingStaminaWhileWaiting.Core;

namespace VisibleSmithingStaminaWhileWaiting.UI;

// One portrait with its stamina bar. The game raises stamina once per hour; the bar glides to the new value during the next hour of game time,
// so it follows the game speed, stands still while the game is paused, and never shows stamina the hero does not have yet.
public class StaminaBarItemVM : ViewModel
{
    private const string PercentTextId = "str_NUMBER_percent";
    private const string PercentVariable = "NUMBER";

    private readonly Hero _hero;
    private readonly ICraftingCampaignBehavior _crafting;
    private CampaignTime _stepStart;
    private float _stepFrom;
    private int _stamina;
    private int _percent = -1;
    private float _leavingSeconds;

    private HeroVM _heroData;
    private string _nameText;
    private float _currentStamina;
    private int _maxStamina;
    private string _staminaPercentage = string.Empty;
    private bool _isLeaving;

    internal StaminaBarItemVM(Hero hero, ICraftingCampaignBehavior crafting)
    {
        _hero = hero;
        _crafting = crafting;
        _heroData = new HeroVM(hero);
        _nameText = hero.FirstName.ToString();
        _maxStamina = crafting.GetMaxHeroCraftingStamina(hero);
        _stamina = crafting.GetHeroCraftingStamina(hero);
        _stepFrom = _stamina;
        _stepStart = CampaignTime.Now;
        Show(_stamina);
    }

    [DataSourceProperty]
    public HeroVM HeroData
    {
        get => _heroData;
        set
        {
            if (value == _heroData) return;
            _heroData = value;
            OnPropertyChangedWithValue(value, nameof(HeroData));
        }
    }

    [DataSourceProperty]
    public string NameText
    {
        get => _nameText;
        set
        {
            if (value == _nameText) return;
            _nameText = value;
            OnPropertyChangedWithValue(value, nameof(NameText));
        }
    }

    [DataSourceProperty]
    public float CurrentStamina
    {
        get => _currentStamina;
        set
        {
            if (value == _currentStamina) return;
            _currentStamina = value;
            OnPropertyChangedWithValue(value, nameof(CurrentStamina));
        }
    }

    [DataSourceProperty]
    public int MaxStamina
    {
        get => _maxStamina;
        set
        {
            if (value == _maxStamina) return;
            _maxStamina = value;
            OnPropertyChangedWithValue(value, nameof(MaxStamina));
        }
    }

    [DataSourceProperty]
    public string StaminaPercentage
    {
        get => _staminaPercentage;
        set
        {
            if (value == _staminaPercentage) return;
            _staminaPercentage = value;
            OnPropertyChangedWithValue(value, nameof(StaminaPercentage));
        }
    }

    // Slides this portrait down, then closes its gap.
    [DataSourceProperty]
    public bool IsLeaving
    {
        get => _isLeaving;
        set
        {
            if (value == _isLeaving) return;
            _isLeaving = value;
            OnPropertyChangedWithValue(value, nameof(IsLeaving));
        }
    }

    // The portrait is out of sight and its gap is closed.
    internal bool HasLeft => _leavingSeconds >= Balance.StaminaBarLeaveSeconds;

    internal bool IsInMainParty => _hero.PartyBelongedTo != null && _hero.PartyBelongedTo == MobileParty.MainParty;

    // The hero really has full stamina.
    internal bool IsRecovered => _stamina >= _maxStamina;

    // The bar shows it too.
    internal bool IsFilled => _currentStamina >= _maxStamina;

    // Every frame while waiting.
    internal void Follow()
    {
        ReadStamina();
        float elapsed = MathF.Clamp(_stepStart.ElapsedHoursUntilNow, 0f, 1f);
        Show(elapsed >= 1f ? _stamina : MathF.Lerp(_stepFrom, _stamina, elapsed));
    }

    // Every frame while leaving, in real time like the animation.
    internal void TickLeaving(float dt) => _leavingSeconds += dt;

    // Every frame after the waiting ended, in real time: the game may be paused now.
    internal void CatchUp(float dt)
    {
        ReadStamina();
        Show(MathF.Min((float)_stamina, _currentStamina + _maxStamina * Balance.StaminaBarCatchUpPerSecond * dt));
    }

    public override void OnFinalize()
    {
        base.OnFinalize();
        _heroData.OnFinalize();
    }

    private void ReadStamina()
    {
        MaxStamina = _crafting.GetMaxHeroCraftingStamina(_hero);
        int stamina = _crafting.GetHeroCraftingStamina(_hero);
        if (stamina == _stamina) return;
        _stamina = stamina;
        _stepFrom = _currentStamina;
        _stepStart = CampaignTime.Now;
    }

    private void Show(float stamina)
    {
        CurrentStamina = stamina;
        int percent = (int)(stamina * Balance.FullStaminaPercent / _maxStamina);
        if (percent == _percent) return;
        _percent = percent;
        GameTexts.SetVariable(PercentVariable, percent);
        StaminaPercentage = GameTexts.FindText(PercentTextId).ToString();
    }
}
