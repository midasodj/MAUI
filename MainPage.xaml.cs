namespace MauiApp1;

public partial class MainPage : ContentPage
{
	private Random random = new();
	private int playerHP = 100;
	private int playerMaxHP = 100;
	private int monsterHP = 80;
	private int monsterMaxHP = 80;

	public MainPage()
	{
		InitializeComponent();
		UpdateHPBars();
	}

	private void OnAttackClicked(object sender, EventArgs e)
	{
		int damage = random.Next(6, 13);
		monsterHP -= damage;
		if (monsterHP < 0) monsterHP = 0;
		UpdateHPBars();
		AddLog($"Вы атаковали на {damage} урона!.");
		if (monsterHP <= 0)
		{
			AddLog("Игрок победил!");
			return;
		}
		MonsterAttak();
	}
	private void AddLog(string text)
	{
		LogLabel.Text += text + "\n";
	}

	private void OnSuperAttackClicked(object sender, EventArgs e)
	{
		int superDamage = random.Next(12, 26);
		monsterHP -= superDamage;
		if (monsterHP < 0) monsterHP = 0;
		UpdateHPBars();
		AddLog($"Вы супер-атаковали на {superDamage} урона!.");
		if (monsterHP <= 0)
		{
			AddLog("Игрок победил супер атакой!");
			return;
		}
		MonsterAttak();
	}

	private void OnHealClicked(object sender, EventArgs e)
	{
		int heal = random.Next(10, 30);
		if (playerHP < 30)
		{
			playerHP += heal;
			AddLog($"Вы восстановили {heal} HP!");
		}
		else
		{
			AddLog($"HP должно быть меньше 30!");
		}
		UpdateHPBars();
		MonsterAttak();
	}

	private void MonsterAttak()
	{
		int damage = random.Next(5, 11);
		playerHP -= damage;
		if (playerHP < 0) playerHP = 0;
		AddLog($"Монстер атаковал на {damage} урона!.");
		if (playerHP <= 0)
		{
			AddLog("Победил Монстр:(");
			return;
		}
		UpdateHPBars();
	}
	private void UpdateHPBars()
	{
		// Игрок
		double playerRatio = (double)playerHP / playerMaxHP;
		PlayerHPBar.ScaleX = playerRatio;

		// Монстр (аналогично)
		double monsterRatio = (double)monsterHP / monsterMaxHP;
		MonsterHPBar.ScaleX = monsterRatio;

		// Обновление текста
		PlayerHPLabel.Text = $"HP: {playerHP}/{playerMaxHP}";
		MonsterHPLabel.Text = $"HP: {monsterHP}/{monsterMaxHP}";
	}
	private void OnResetClicked(object sender, EventArgs e)
	{
		playerHP = playerMaxHP;
		monsterHP = monsterMaxHP;
		AddLog("Началась новая игра!");
		UpdateHPBars();
	}
}

