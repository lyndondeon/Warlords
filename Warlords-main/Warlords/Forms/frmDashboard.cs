using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Warlords.Enum;
using Warlords.Forms;
using Warlords.Models;

namespace Warlords
{
    public partial class frmDashboard : Form
    {
        private clsPlayer player;

        private List<clsMonster> monsters;
        private static readonly List<Func<clsMonster>> MonsterFactories = new()
        {
            clsMonsterStats.CreateSlime,
            clsMonsterStats.CreateZombie,
            clsMonsterStats.CreateBandits,
            clsMonsterStats.CreateWolf,
        };
        private Random random = new Random();

        private clsMonster currentMonster;

        private bool inBattle = false;
        private bool extraTurn = false;



        public frmDashboard(clsPlayer player)
        {
            InitializeComponent();
            this.player = player;
        }

        private void frmDashboard_Load(object sender, EventArgs e)
        {
            monsters = clsMonsterStats.GetAllMonsters();



            lblUsername.Text = player.Username;
            lblplayerLevel.Text = player.Level.ToString();

            pbCharacter.Image = player.Character.Portrait;

            //lblLocation.Text = player.Location;
            lblGold.Text = player.Gold.ToString("N0");

            DisplaySkills();

            playerLevel(player.Character);

            showUpdateBars();
            showPlayerStats();


            UpdateBattleUI();


        }

        private void UpdateBattleUI()
        {
            if (!inBattle)
            {
                pnlmonsterInfo.Hide();

                btnOp1.Visible = false;
                btnOp2.Visible = false;
                btnOp3.Visible = false;
                btnOp4.Visible = false;
                btnExplore.Visible = true;
                btnExplore.Text = "Explore";
            }
            else
            {
                pnlmonsterInfo.Show();

                showMonsterStats();

                btnOp1.Visible = true;
                btnOp2.Visible = true;
                btnOp3.Visible = true;
                btnOp4.Visible = true;
                btnExplore.Text = "Run";
            }
        }

        ///////////////////// MONSTER GENERATION /////////////////////
        private int GenerateMonsterLevel(int playerLevel)
        {
            int roll = random.Next(1, 101);
            int level;

            if (roll <= 30)
            {
                level = playerLevel;
            }
            else if (roll <= 55)
            {
                level = playerLevel + RandomSign() * 1;
            }
            else if (roll <= 75)
            {
                level = playerLevel + RandomSign() * 2;
            }
            else if (roll <= 90)
            {
                level = playerLevel + RandomSign() * 3;
            }
            else if (roll <= 97)
            {
                level = playerLevel + RandomSign() * 4;
            }
            else
            {
                level = playerLevel + RandomSign() * 5;
            }

            return Math.Max(1, level); // Hindi bababa sa Level 1
        }

        private int RandomSign()
        {
            return random.Next(2) == 0 ? -1 : 1;
        }

        ///////////////////////////////////////////////////////////////


        private void monsterRarity(clsMonster monster)
        {
            rtbEventLogs.AppendText("A wild Level ");
            rtbEventLogs.AppendText($"{monster.Level} ");

            switch (monster.Rarity)
            {
                case enumRarity.Common:
                    rtbEventLogs.SelectionColor = Color.Black;
                    rtbEventLogs.SelectionFont = new Font(rtbEventLogs.Font, FontStyle.Bold);
                    break;

                case enumRarity.Uncommon:
                    rtbEventLogs.SelectionColor = Color.LimeGreen;
                    rtbEventLogs.SelectionFont = new Font(rtbEventLogs.Font, FontStyle.Bold);
                    break;

                case enumRarity.Rare:
                    rtbEventLogs.SelectionColor = Color.MediumOrchid;
                    rtbEventLogs.SelectionFont = new Font(rtbEventLogs.Font, FontStyle.Bold);
                    break;

                case enumRarity.Mythical:
                    rtbEventLogs.SelectionColor = Color.Orange;
                    rtbEventLogs.SelectionFont = new Font(rtbEventLogs.Font, FontStyle.Bold);
                    break;

                case enumRarity.Boss:
                    rtbEventLogs.SelectionColor = Color.Red;
                    rtbEventLogs.SelectionFont = new Font(rtbEventLogs.Font, FontStyle.Bold);
                    break;
            }

            rtbEventLogs.AppendText(monster.Name);

            // Reset
            rtbEventLogs.SelectionColor = rtbEventLogs.ForeColor;
            rtbEventLogs.SelectionFont = new Font(rtbEventLogs.Font, FontStyle.Regular);

            rtbEventLogs.AppendText(" appeared!\n");
        }

        private enumRarity GenerateMonsterRarity()
        {
            int roll = random.Next(1, 101);

            if (roll <= 60)
            {
                return enumRarity.Common;
            }
            else if (roll <= 85)
            {
                return enumRarity.Uncommon;
            }
            else if (roll <= 95)
            {
                return enumRarity.Rare;
            }
            else if (roll <= 99)
            {
                return enumRarity.Mythical;
            }
            else
                return enumRarity.Boss;
        }

        private int GetRarityValue(enumRarity rarity)
        {
            switch (rarity)
            {
                case enumRarity.Common:
                    return 1;

                case enumRarity.Uncommon:
                    return 2;

                case enumRarity.Rare:
                    return 3;

                case enumRarity.Mythical:
                    return 4;

                case enumRarity.Boss:
                    return 5;

                default:
                    return 1;
            }
        }





        private void btnExplore_Click(object sender, EventArgs e)
        {
            currentMonster = MonsterFactories[random.Next(MonsterFactories.Count)]();

            currentMonster.Level = GenerateMonsterLevel(player.Level);
            currentMonster.Rarity = GenerateMonsterRarity();


            monsterAttackMultiplier(currentMonster);

            currentMonster.monsterCurrentHP = currentMonster.HP;

            inBattle = true;
            UpdateBattleUI();

            rtbEventLogs.Clear();

            rtbEventLogs.AppendText("You explored the nearby area.\n\n");

            monsterRarity(currentMonster);

            rtbEventLogs.AppendText("What do you want to do?\n\n");

        }






        ToolTip tip = new ToolTip();

        private void lbActionLogs_MouseMove(object sender, MouseEventArgs e)
        {
            int index = lbActionLogs.IndexFromPoint(e.Location);

            if (index <= 0)
                return;

            clsSkills skill = player.Character.Skills[index - 1];

            tip.SetToolTip(lbActionLogs,
                $"{skill.Description}\n" +
                $"Mana Cost: {skill.ManaCost}\n" +
                $"Effect: {skill.Effect}");
        }



        private void DisplaySkills()
        {
            lbActionLogs.Items.Clear();

            int option = 1;

            foreach (clsSkills skill in player.Character.Skills)
            {
                lbActionLogs.Items.Add($"Option {option++}: {skill.Name}");
            }

            lbActionLogs.Items.Add($"Option {option}: Run");
        }




        private void btnOp1_Click(object sender, EventArgs e)
        {
            ExecuteOption(0);

        }

        private void btnOp2_Click(object sender, EventArgs e)
        {
            ExecuteOption(1);

        }

        private void btnOp3_Click(object sender, EventArgs e)
        {
            ExecuteOption(2);

        }

        private void btnOp4_Click(object sender, EventArgs e)
        {
            ExecuteOption(3);

        }


        private void pbClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pbClose_MouseEnter(object sender, EventArgs e)
        {
            pbClose.Size = new Size(33, 33);
            pbClose.Location = new Point(pbClose.Left - 1, pbClose.Top - 1);
        }

        private void pbClose_MouseLeave(object sender, EventArgs e)
        {
            pbClose.Size = new Size(30, 30);
            pbClose.Location = new Point(pbClose.Left + 1, pbClose.Top + 1);
        }


        private void pbInventory_Click(object sender, EventArgs e)
        {
            frmInventory inventory = new frmInventory(player);
            inventory.ShowDialog();
        }

        private void pbInventory_MouseEnter(object sender, EventArgs e)
        {
            pbInventory.Size = new Size(43, 43);
            pbInventory.Location = new Point(pbInventory.Left - 1, pbInventory.Top - 1);
        }

        private void pbInventory_MouseLeave(object sender, EventArgs e)
        {
            pbInventory.Size = new Size(40, 40);
            pbInventory.Location = new Point(pbInventory.Left + 1, pbInventory.Top + 1);
        }

        ///////////////////////// CHARACTER LEVEL FORMULA /////////////////////////
        private void playerLevel(clsCharacter character)
        {
            player.playerAttack = player.Character.Attack + (player.Level * player.Character.growthAttack);
            player.playerDefense = player.Character.Defense + (player.Level * player.Character.growthDefense);
            player.playerMana = player.Character.Mana + (player.Level * player.Character.growthMana);
            player.playerSpeed = player.Character.Speed + (player.Level * player.Character.growthSpeed);
            player.playerHP = player.Character.HP + (player.Level * 5 * player.Character.growthHP);
            player.playerDamageType = character.DamageType;

            player.playerCurrentHP = player.playerHP;
            player.playerCurrentMana = player.playerMana;
        }

        ///////////////////////////////////////////////////////////////////////////

        /////////////////////////// MONSTER LEVEL FORMULA ///////////////////////////
        private void monsterAttackMultiplier(clsMonster monster)
        {
            int rarityValue = GetRarityValue(monster.Rarity);

            monster.Attack = monster.Attack + (monster.Level * rarityValue);
            monster.Defense = monster.Defense + (monster.Level * 5 * rarityValue);
            monster.Speed = monster.Speed + (monster.Level * rarityValue);
            monster.HP = monster.HP + (monster.Level * 20 * rarityValue);

        }
        /////////////////////////////////////////////////////////////////////////////////


        ///////////////////////////////////////////// BATTLE /////////////////////////////////////////////
        private void ExecuteOption(int index)
        {
            bool isExtraTurn = extraTurn;
            extraTurn = false;

            if (index >= player.Character.Skills.Count)
                return;

            clsSkills skill = player.Character.Skills[index];


            float rawDamage = player.playerAttack * skill.Damage;
            float mitigation = currentMonster.Defense / (currentMonster.Defense + 100f);
            float damage = rawDamage * (1f - mitigation);

            if (damage < 1)
                damage = 1;

            float finalDamage = damage;

            if (currentMonster.HasShield)
            {
                if (currentMonster.Shield >= finalDamage)
                {
                    currentMonster.Shield -= finalDamage;
                    finalDamage = 0;
                }
                else
                {
                    finalDamage -= currentMonster.Shield;
                    currentMonster.Shield = 0;
                    currentMonster.HasShield = false;
                }
            }

            currentMonster.monsterCurrentHP -= (int)finalDamage;

            rtbEventLogs.AppendText($"\n");
            rtbEventLogs.AppendText($"\nYou used {skill.Name}!");
            rtbEventLogs.AppendText($"\nDealing {damage} damage!");


            ApplySkillEffect(skill, true);

            if (skill.Effect == enumSkillEffects.Heal)
            {
                btnOp1.Enabled = false;
                btnOp2.Enabled = false;
                btnOp3.Enabled = false;
                btnOp4.Enabled = false;

                tmrMonsterAttack.Start();
                return;
            }

            //rtbEventLogs.Clear(); // Clear EventLogs

            if (player.IsFrozen)
            {
                rtbEventLogs.AppendText($"\n");
                rtbEventLogs.AppendText("\nYou are Frozen and cannot attack!");

                ApplyFreeze();

                return;
            }
            if (player.IsStunned)
            {
                rtbEventLogs.AppendText($"\n");
                rtbEventLogs.AppendText("\nYou are Stunned and cannot attack!");

                ApplyStun();

                return;
            }




            if (currentMonster.monsterCurrentHP <= 0)
            {
                currentMonster.monsterCurrentHP = 0;

                int exp = ComputeExp();

                AddExp(exp);

                inBattle = false;

                showMonsterStats();

                rtbEventLogs.AppendText($"\n");
                rtbEventLogs.AppendText($"\n{currentMonster.Name} was defeated!");
                rtbEventLogs.AppendText($"\n");
                rtbEventLogs.AppendText($"\nYou gained {exp} EXP!");

                RollLoot();


                UpdateBattleUI();

                return;
            }

            showMonsterStats();

            if (!extraTurn && CanAttackAgain(player.playerSpeed, currentMonster.Speed))
            {
                extraTurn = true;

                rtbEventLogs.AppendText("\n");
                rtbEventLogs.AppendText("\nYour speed lets you attack again!");

                return;
            }

            btnOp1.Enabled = false;
            btnOp2.Enabled = false;
            btnOp3.Enabled = false;
            btnOp4.Enabled = false;

            if (!isExtraTurn)
            {
                tmrMonsterAttack.Start();
            }
            else
            {
                tmrMonsterAttack.Start();
            }

        }

        private void MonsterAttack()
        {
            //rtbEventLogs.Clear(); // Clear Event Logs

            if (!inBattle)
                return;


            if (currentMonster.IsFrozen)
            {
                rtbEventLogs.AppendText($"\n");
                rtbEventLogs.AppendText($"\n{currentMonster.Name} is Frozen and cannot attack!");
                rtbEventLogs.AppendText($"\n");

                ApplyFreeze();

                return;
            }
            if (currentMonster.IsStunned)
            {
                rtbEventLogs.AppendText($"\n");
                rtbEventLogs.AppendText($"\n{currentMonster.Name} is Stunned and cannot attack!");
                rtbEventLogs.AppendText($"\n");

                ApplyStun();

                return;
            }


            clsSkills skill = currentMonster.Skills[random.Next(currentMonster.Skills.Count)];



            float rawDamage = currentMonster.Attack * skill.Damage;
            float mitigation = player.playerDefense / (player.playerDefense + 100f);
            float damage = rawDamage * (1f - mitigation);

            if (damage < 1)
                damage = 1;

            float finalDamage = damage;

            if (player.HasShield)
            {
                if (player.Shield >= finalDamage)
                {
                    player.Shield -= finalDamage;
                    finalDamage = 0;
                }
                else
                {
                    finalDamage -= player.Shield;
                    player.Shield = 0;
                    player.HasShield = false;
                }
            }

            player.playerCurrentHP -= (int)finalDamage;

            if (player.playerCurrentHP < 0)
                player.playerCurrentHP = 0;

            showUpdateBars();
            showPlayerStats();

            if (inBattle && CanAttackAgain(currentMonster.Speed, player.playerSpeed))
            {
                rtbEventLogs.AppendText("\n");
                rtbEventLogs.AppendText($"\n{currentMonster.Name} attacks again!");

                MonsterAttack();

                return;
            }

            rtbEventLogs.AppendText($"\n");
            rtbEventLogs.AppendText($"\n{currentMonster.Name} used {skill.Name}!");
            rtbEventLogs.AppendText($"\nYou received {Math.Round(damage)} damage.");
            rtbEventLogs.AppendText($"\n");

            ApplySkillEffect(skill, false);

            if (skill.Effect == enumSkillEffects.Heal)
            {
                return;
            }

            if (player.playerCurrentHP <= 0)
            {
                MessageBox.Show(
                    "You have been defeated.\n\nGame Over!",
                    "Game Over",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Application.Exit(); // o anumang gusto mong mangyari
            }
        }


        private bool CanAttackAgain(float attackerSpeed, float defenderSpeed)
        {
            float difference = attackerSpeed - defenderSpeed;

            if (difference < 10)
                return false;

            int chance;

            if (difference >= 100)
                chance = 60;
            else if (difference >= 80)
                chance = 50;
            else if (difference >= 60)
                chance = 40;
            else if (difference >= 40)
                chance = 30;
            else if (difference >= 20)
                chance = 20;
            else
                chance = 10;

            return random.Next(100) < chance;
        }


        private void ApplySkillEffect(clsSkills skill, bool isPlayerCaster)
        {
            switch (skill.Effect)
            {
                case enumSkillEffects.Freeze:
                    if (random.Next(100) < 50)
                    {
                        if (isPlayerCaster)
                        {
                            currentMonster.IsFrozen = true;
                            currentMonster.FreezeTurns = 2;
                        }
                        else
                        {
                            player.IsFrozen = true;
                            player.FreezeTurns = 2;
                        }
                    }
                    else
                    {
                        rtbEventLogs.AppendText($"\n{currentMonster.Name} resisted Freeze!");
                        rtbEventLogs.AppendText("\nYou resisted Freeze!");
                    }

                    break;

                case enumSkillEffects.Burn:
                    if (isPlayerCaster)
                    {
                        currentMonster.IsBurning = true;
                        currentMonster.BurnTurns = 2;
                    }
                    else
                    {
                        player.IsBurning = true;
                        player.BurnTurns = 2;
                    }
                    break;

                case enumSkillEffects.Slow:
                    if (isPlayerCaster)
                    {
                        if (!currentMonster.IsSlowed)
                        {
                            currentMonster.IsSlowed = true;
                            currentMonster.SlowTurns = 2;


                            currentMonster.OriginalSpeed = currentMonster.Speed;
                            currentMonster.Speed *= 0.5f;

                            rtbEventLogs.AppendText($"\n{currentMonster.Name} is Slowed!");
                        }
                    }
                    else
                    {
                        if (!player.IsSlowed)
                        {
                            player.IsSlowed = true;
                            player.SlowTurns = 2;

                            player.OriginalSpeed = player.playerSpeed;
                            player.playerSpeed *= 0.5f;

                            rtbEventLogs.AppendText("\nYou are Slowed!");
                        }
                    }
                    break;


                case enumSkillEffects.Stun:
                    if (random.Next(100) < 50)
                    {
                        if (isPlayerCaster)
                        {
                            currentMonster.IsStunned = true;
                            currentMonster.StunTurns = 1;

                            rtbEventLogs.AppendText($"\n{currentMonster.Name} has been Stunned!");
                        }
                        else
                        {
                            player.IsStunned = true;
                            player.StunTurns = 1;

                            rtbEventLogs.AppendText("\nYou have been Stunned!");
                        }
                    }
                    break;

                case enumSkillEffects.Poison:
                    if (isPlayerCaster)
                    {
                        currentMonster.IsPoisoned = true;
                        currentMonster.PoisonTurns = 3;
                        currentMonster.PoisonDamage = 1;

                        rtbEventLogs.AppendText($"\n{currentMonster.Name} has been Poisoned!");
                    }
                    else
                    {
                        player.IsPoisoned = true;
                        player.PoisonTurns = 3;
                        player.PoisonDamage = 1;

                        rtbEventLogs.AppendText("\nYou have been Poisoned!");
                    }

                    break;

                case enumSkillEffects.Bleed:
                    if (isPlayerCaster)
                    {
                        currentMonster.IsBleeding = true;
                        currentMonster.BleedTurns = 2;

                        rtbEventLogs.AppendText($"\n{currentMonster.Name} is Bleeding!");
                    }
                    else
                    {
                        player.IsBleeding = true;
                        player.BleedTurns = 2;

                        rtbEventLogs.AppendText("\nYou are Bleeding!");
                    }
                    break;

                case enumSkillEffects.Unarmed:
                    if (isPlayerCaster)
                    {
                        if (!currentMonster.IsUnarmed)
                        {
                            currentMonster.OriginalDefense = currentMonster.Defense;

                            currentMonster.Defense = 0;
                            currentMonster.IsUnarmed = true;
                            currentMonster.UnarmedTurns = 2;

                            rtbEventLogs.AppendText($"\n{currentMonster.Name} is now Unarmed!");
                        }
                    }
                    else
                    {
                        if (!player.IsUnarmed)
                        {
                            player.OriginalDefense = player.playerDefense;

                            player.playerDefense = 0;
                            player.IsUnarmed = true;
                            player.UnarmedTurns = 2;

                            rtbEventLogs.AppendText("\nYou are now Unarmed!");
                        }
                    }
                    break;

                case enumSkillEffects.Shield:

                    if (isPlayerCaster)
                    {
                        player.Shield = player.playerDefense * 2;
                        player.HasShield = true;

                        rtbEventLogs.AppendText($"\nYou gained {player.Shield} Shield!");
                    }
                    else
                    {
                        currentMonster.Shield = currentMonster.Defense * 2;
                        currentMonster.HasShield = true;

                        rtbEventLogs.AppendText($"\n{currentMonster.Name} gained {currentMonster.Shield} Shield!");
                    }

                    break;

                case enumSkillEffects.IncreaseArmor:
                    if (isPlayerCaster)
                    {
                        float defenseBonus = player.playerDefense * 0.10f;
                        int hpBonus = (int)(player.playerHP * 0.10f);

                        player.playerDefense += defenseBonus;
                        player.playerHP += hpBonus;
                        player.playerCurrentHP += hpBonus;

                        player.ArmorBonusDefense += defenseBonus;
                        player.ArmorBonusHP += hpBonus;

                        player.ArmorTurns = 4;

                        rtbEventLogs.AppendText("\nYour Armor increased!");
                    }
                    else
                    {
                        float defenseBonus = currentMonster.Defense * 0.10f;
                        int hpBonus = (int)(currentMonster.HP * 0.10f);

                        currentMonster.Defense += defenseBonus;
                        currentMonster.HP += hpBonus;
                        currentMonster.monsterCurrentHP += hpBonus;

                        currentMonster.ArmorBonusDefense += defenseBonus;
                        currentMonster.ArmorBonusHP += hpBonus;

                        currentMonster.ArmorTurns = 4;

                        rtbEventLogs.AppendText($"\n{currentMonster.Name}'s Armor increased!");
                    }
                    break;

                case enumSkillEffects.IncreaseSpeed:
                    if (isPlayerCaster)
                    {
                        if (!player.IsSpeedBoosted)
                        {
                            player.OriginalSpeedBoost = player.playerSpeed;
                            player.playerSpeed *= 2f;

                            player.IsSpeedBoosted = true;
                            player.SpeedBoostTurns = 2;

                            rtbEventLogs.AppendText("\nYour Speed increased!");
                        }
                    }
                    else
                    {
                        if (!currentMonster.IsSpeedBoosted)
                        {
                            currentMonster.OriginalSpeedBoost = currentMonster.Speed;
                            currentMonster.Speed *= 2f;

                            currentMonster.IsSpeedBoosted = true;
                            currentMonster.SpeedBoostTurns = 2;

                            rtbEventLogs.AppendText($"\n{currentMonster.Name}'s Speed increased!");
                        }
                    }

                    break;

                case enumSkillEffects.HighMorale:
                    if (isPlayerCaster)
                    {
                        if (!player.HasHighMorale)
                        {
                            player.OriginalAttack = player.playerAttack;
                            player.OriginalDefense = player.playerDefense;
                            player.OriginalSpeed = player.playerSpeed;
                            player.OriginalHP = player.playerHP;

                            player.playerAttack *= 2;
                            player.playerDefense *= 2;
                            player.playerSpeed *= 2;

                            int hpGain = player.playerHP;
                            player.playerHP += hpGain;
                            player.playerCurrentHP += hpGain;

                            player.HasHighMorale = true;
                            player.HighMoraleTurns = 2;

                            rtbEventLogs.AppendText("\nYou are filled with High Morale!");
                        }
                    }
                    else
                    {
                        if (!currentMonster.HasHighMorale)
                        {
                            currentMonster.OriginalAttack = currentMonster.Attack;
                            currentMonster.OriginalDefense = currentMonster.Defense;
                            currentMonster.OriginalSpeed = currentMonster.Speed;
                            currentMonster.OriginalHP = currentMonster.HP;

                            currentMonster.Attack *= 2;
                            currentMonster.Defense *= 2;
                            currentMonster.Speed *= 2;

                            int hpGain = currentMonster.HP;
                            currentMonster.HP += hpGain;
                            currentMonster.monsterCurrentHP += hpGain;

                            currentMonster.HasHighMorale = true;
                            currentMonster.HighMoraleTurns = 2;

                            rtbEventLogs.AppendText($"\n{currentMonster.Name} is filled with High Morale!");
                        }
                    }

                    break;

                case enumSkillEffects.Heal:
                    if (isPlayerCaster)
                    {
                        int heal = (int)player.playerAttack;

                        player.playerCurrentHP += heal;

                        if (player.playerCurrentHP > player.playerHP)
                            player.playerCurrentHP = player.playerHP;

                        showPlayerStats();
                        showUpdateBars();

                        rtbEventLogs.AppendText($"\nYou recovered {heal} HP!");
                    }
                    else
                    {
                        int heal = (int)currentMonster.Attack;

                        currentMonster.monsterCurrentHP += heal;

                        if (currentMonster.monsterCurrentHP > currentMonster.HP)
                            currentMonster.monsterCurrentHP = currentMonster.HP;

                        showMonsterStats();

                        rtbEventLogs.AppendText($"\n{currentMonster.Name} recovered {heal} HP!");
                    }

                    break;

                default:
                    // Damage lang
                    break;
            }
        }

        private void ApplyBurn()
        {
            // Monster
            if (currentMonster.IsBurning)
            {
                currentMonster.monsterCurrentHP -= 2;

                if (currentMonster.monsterCurrentHP < 0)
                    currentMonster.monsterCurrentHP = 0;

                currentMonster.BurnTurns--;

                rtbEventLogs.AppendText($"\n{currentMonster.Name} received 2 Burn damage.");
                rtbEventLogs.AppendText($"\n");

                if (currentMonster.BurnTurns <= 0)
                    currentMonster.IsBurning = false;
            }

            // Player
            if (player.IsBurning)
            {
                player.playerCurrentHP -= 2;

                if (player.playerCurrentHP < 0)
                    player.playerCurrentHP = 0;

                player.BurnTurns--;

                rtbEventLogs.AppendText($"\nYou received 2 Burn damage.");

                if (player.BurnTurns <= 0)
                    player.IsBurning = false;
            }

            showMonsterStats();
            showPlayerStats();
            showUpdateBars();
        }

        private void ApplyFreeze()
        {
            // Monster
            if (currentMonster.IsFrozen)
            {
                currentMonster.monsterCurrentHP -= 1;

                if (currentMonster.monsterCurrentHP < 0)
                    currentMonster.monsterCurrentHP = 0;

                currentMonster.FreezeTurns--;

                rtbEventLogs.AppendText($"\n{currentMonster.Name} is Frozen!");
                rtbEventLogs.AppendText($"\n{currentMonster.Name} received 1 Freeze damage.");

                if (currentMonster.FreezeTurns <= 0)
                    currentMonster.IsFrozen = false;
            }

            // Player
            if (player.IsFrozen)
            {
                player.playerCurrentHP -= 1;

                if (player.playerCurrentHP < 0)
                    player.playerCurrentHP = 0;

                player.FreezeTurns--;

                rtbEventLogs.AppendText($"\nYou are Frozen!");
                rtbEventLogs.AppendText($"\nYou received 1 Freeze damage.");

                if (player.FreezeTurns <= 0)
                    player.IsFrozen = false;
            }

            showMonsterStats();
            showPlayerStats();
            showUpdateBars();
        }
        private void ApplySlow()
        {
            if (currentMonster.IsSlowed)
            {
                currentMonster.SlowTurns--;

                if (currentMonster.SlowTurns <= 0)
                {
                    currentMonster.Speed = currentMonster.OriginalSpeed;
                    currentMonster.IsSlowed = false;

                    rtbEventLogs.AppendText($"\n{currentMonster.Name}'s Speed returned to normal.");
                }
            }

            if (player.IsSlowed)
            {
                player.SlowTurns--;

                if (player.SlowTurns <= 0)
                {
                    player.playerSpeed = player.OriginalSpeed;
                    player.IsSlowed = false;

                    rtbEventLogs.AppendText("\nYour Speed returned to normal.");
                }
            }
        }

        private void ApplyPoison()
        {
            // Monster
            if (currentMonster.IsPoisoned)
            {
                currentMonster.monsterCurrentHP -= currentMonster.PoisonDamage;

                if (currentMonster.monsterCurrentHP < 0)
                    currentMonster.monsterCurrentHP = 0;

                rtbEventLogs.AppendText($"\n{currentMonster.Name} received {currentMonster.PoisonDamage} Poison damage.");

                currentMonster.PoisonDamage++;
                currentMonster.PoisonTurns--;

                if (currentMonster.PoisonTurns <= 0)
                {
                    currentMonster.IsPoisoned = false;
                    currentMonster.PoisonDamage = 0;
                }
            }

            // Player
            if (player.IsPoisoned)
            {
                player.playerCurrentHP -= player.PoisonDamage;

                if (player.playerCurrentHP < 0)
                    player.playerCurrentHP = 0;

                rtbEventLogs.AppendText($"\nYou received {player.PoisonDamage} Poison damage.");

                player.PoisonDamage++;
                player.PoisonTurns--;

                if (player.PoisonTurns <= 0)
                {
                    player.IsPoisoned = false;
                    player.PoisonDamage = 0;
                }
            }

            showMonsterStats();
            showPlayerStats();
            showUpdateBars();
        }

        private void ApplyStun()
        {
            if (currentMonster.IsStunned)
            {
                currentMonster.StunTurns--;

                if (currentMonster.StunTurns <= 0)
                    currentMonster.IsStunned = false;
            }

            if (player.IsStunned)
            {
                player.StunTurns--;

                if (player.StunTurns <= 0)
                    player.IsStunned = false;
            }
        }

        private void ApplyBleed()
        {
            // Monster
            if (currentMonster.IsBleeding)
            {
                int bleedDamage = (int)(currentMonster.HP * 0.2f);

                if (bleedDamage < 1)
                    bleedDamage = 1;

                currentMonster.monsterCurrentHP -= bleedDamage;

                if (currentMonster.monsterCurrentHP < 0)
                    currentMonster.monsterCurrentHP = 0;

                currentMonster.BleedTurns--;

                rtbEventLogs.AppendText($"\n{currentMonster.Name} received {bleedDamage} Bleed damage.");

                if (currentMonster.BleedTurns <= 0)
                    currentMonster.IsBleeding = false;
            }

            // Player
            if (player.IsBleeding)
            {
                int bleedDamage = (int)(player.playerHP * 0.10f);

                if (bleedDamage < 1)
                    bleedDamage = 1;

                player.playerCurrentHP -= bleedDamage;

                if (player.playerCurrentHP < 0)
                    player.playerCurrentHP = 0;

                player.BleedTurns--;

                rtbEventLogs.AppendText($"\nYou received {bleedDamage} Bleed damage.");

                if (player.BleedTurns <= 0)
                    player.IsBleeding = false;
            }

            showMonsterStats();
            showPlayerStats();
            showUpdateBars();
        }

        private void ApplyUnarmed()
        {
            // Monster
            if (currentMonster.IsUnarmed)
            {
                currentMonster.UnarmedTurns--;

                if (currentMonster.UnarmedTurns <= 0)
                {
                    currentMonster.Defense = currentMonster.OriginalDefense;
                    currentMonster.IsUnarmed = false;

                    rtbEventLogs.AppendText($"\n{currentMonster.Name}'s defense has returned.");
                }
            }

            // Player
            if (player.IsUnarmed)
            {
                player.UnarmedTurns--;

                if (player.UnarmedTurns <= 0)
                {
                    player.playerDefense = player.OriginalDefense;
                    player.IsUnarmed = false;

                    rtbEventLogs.AppendText("\nYour defense has returned.");
                }
            }

            showMonsterStats();
            showPlayerStats();
        }

        private void ApplyIncreaseArmor()
        {
            // Player
            if (player.ArmorTurns > 0)
            {
                player.ArmorTurns--;

                if (player.ArmorTurns <= 0)
                {
                    player.playerDefense -= player.ArmorBonusDefense;
                    player.playerHP -= player.ArmorBonusHP;

                    if (player.playerCurrentHP > player.playerHP)
                        player.playerCurrentHP = player.playerHP;

                    player.ArmorBonusDefense = 0;
                    player.ArmorBonusHP = 0;

                    rtbEventLogs.AppendText("\nYour Armor buff has worn off.");
                }
            }

            // Monster
            if (currentMonster.ArmorTurns > 0)
            {
                currentMonster.ArmorTurns--;

                if (currentMonster.ArmorTurns <= 0)
                {
                    currentMonster.Defense -= currentMonster.ArmorBonusDefense;
                    currentMonster.HP -= currentMonster.ArmorBonusHP;

                    if (currentMonster.monsterCurrentHP > currentMonster.HP)
                        currentMonster.monsterCurrentHP = currentMonster.HP;

                    currentMonster.ArmorBonusDefense = 0;
                    currentMonster.ArmorBonusHP = 0;

                    rtbEventLogs.AppendText($"\n{currentMonster.Name}'s Armor buff has worn off.");
                }
            }

            showPlayerStats();
            showMonsterStats();
            showUpdateBars();
        }

        private void ApplyIncreaseSpeed()
        {
            // Player
            if (player.IsSpeedBoosted)
            {
                player.SpeedBoostTurns--;

                if (player.SpeedBoostTurns <= 0)
                {
                    player.playerSpeed = player.OriginalSpeedBoost;
                    player.IsSpeedBoosted = false;

                    rtbEventLogs.AppendText("\nYour Speed Boost has worn off.");
                }
            }

            // Monster
            if (currentMonster.IsSpeedBoosted)
            {
                currentMonster.SpeedBoostTurns--;

                if (currentMonster.SpeedBoostTurns <= 0)
                {
                    currentMonster.Speed = currentMonster.OriginalSpeedBoost;
                    currentMonster.IsSpeedBoosted = false;

                    rtbEventLogs.AppendText($"\n{currentMonster.Name}'s Speed Boost has worn off.");
                }
            }

            showPlayerStats();
            showMonsterStats();
        }

        private void ApplyHighMorale()
        {
            // Player
            if (player.HasHighMorale)
            {
                player.HighMoraleTurns--;

                if (player.HighMoraleTurns <= 0)
                {
                    player.playerAttack = player.OriginalAttack;
                    player.playerDefense = player.OriginalDefense;
                    player.playerSpeed = player.OriginalSpeed;

                    player.playerHP = player.OriginalHP;

                    if (player.playerCurrentHP > player.playerHP)
                        player.playerCurrentHP = player.playerHP;

                    player.HasHighMorale = false;

                    rtbEventLogs.AppendText("\nYour High Morale has faded.");
                }
            }

            // Monster
            if (currentMonster.HasHighMorale)
            {
                currentMonster.HighMoraleTurns--;

                if (currentMonster.HighMoraleTurns <= 0)
                {
                    currentMonster.Attack = currentMonster.OriginalAttack;
                    currentMonster.Defense = currentMonster.OriginalDefense;
                    currentMonster.Speed = currentMonster.OriginalSpeed;

                    currentMonster.HP = currentMonster.OriginalHP;

                    if (currentMonster.monsterCurrentHP > currentMonster.HP)
                        currentMonster.monsterCurrentHP = currentMonster.HP;

                    currentMonster.HasHighMorale = false;

                    rtbEventLogs.AppendText($"\n{currentMonster.Name}'s High Morale faded.");
                }
            }

            showPlayerStats();
            showMonsterStats();
            showUpdateBars();
        }





        private void tmrMonsterAttack_Tick(object sender, EventArgs e)
        {
            tmrMonsterAttack.Stop();

            if (!inBattle)
                return;

            MonsterAttack();

            ApplyBurn();
            ApplyFreeze();
            ApplySlow();
            ApplyPoison();
            ApplyBleed();
            ApplyUnarmed();
            ApplyIncreaseArmor();
            ApplyIncreaseSpeed();
            ApplyHighMorale();

            btnOp1.Enabled = true;
            btnOp2.Enabled = true;
            btnOp3.Enabled = true;
            btnOp4.Enabled = true;
        }


        private float GetRarityMultiplier(enumRarity rarity)
        {
            switch (rarity)
            {
                case enumRarity.Common:
                    return 2f;

                case enumRarity.Uncommon:
                    return 4f;

                case enumRarity.Rare:
                    return 6f;

                case enumRarity.Mythical:
                    return 8f;

                case enumRarity.Boss:
                    return 10f;

                default:
                    return 2f;
            }
        }

        private float GetGapMultiplier(int gap)
        {
            switch (gap)
            {
                case -5: return 0.8f;
                case -4: return 0.6f;
                case -3: return 0.4f;
                case -2: return 0.2f;

                case -1: return 2f;
                case 0: return 2f;
                case 1: return 2f;
                case 2: return 4f;
                case 3: return 6f;
                case 4: return 8f;
                default: return 10f; // +5 pataas
            }
        }

        private int ComputeExp()
        {
            float baseExp = currentMonster.Level * 2f;

            float rarityMultiplier = GetRarityMultiplier(currentMonster.Rarity);

            int gap = currentMonster.Level - player.Level;

            float gapMultiplier = GetGapMultiplier(gap);

            float finalExp = baseExp * rarityMultiplier * gapMultiplier;

            return (int)Math.Round(finalExp);
        }


        ///////////////////////////////////////////////////////////////////////////////////////////////////


        ////////////////////////////////////////////////// DISPLAY SECTION //////////////////////////////////////////////////
        private void showPlayerStats()
        {
            lblplayerAttack.Text = player.playerAttack.ToString();
            lblplayerDefense.Text = player.playerDefense.ToString();
            lblplayerSpeed.Text = player.playerSpeed.ToString();

            lblplayerHP.Text = $"{player.playerCurrentHP} / {player.playerHP}";
            lblplayerMana.Text = $"{player.playerCurrentMana} / {player.playerMana}";

            pbarLevel.Maximum = player.RequiredExp;
            pbarLevel.Value = Math.Min(player.CurrentExp, player.RequiredExp);
            lblplayerExp.Text = $"{player.CurrentExp} / {player.RequiredExp}";
        }

        private void showUpdateBars()
        {
            pbarHP.Maximum = player.playerHP;
            pbarHP.Value = player.playerCurrentHP;

            pbarMana.Maximum = player.playerMana;
            pbarMana.Value = player.playerCurrentMana;
        }

        private void showMonsterStats()
        {
            lblmonsterName.Text = currentMonster.Name.ToString();
            lblmonsterRarity.Text = currentMonster.Rarity.ToString();
            lblmonsterLevel.Text = currentMonster.Level.ToString();
            pbEnemy.Image = currentMonster.Portrait;

            lblmonsterAttack.Text = currentMonster.Attack.ToString();
            lblmonsterDefense.Text = currentMonster.Defense.ToString();
            lblmonsterSpeed.Text = currentMonster.Speed.ToString();
            lblmonsterHP.Text = currentMonster.HP.ToString();

            lblmonsterHP.Text = $"{currentMonster.monsterCurrentHP} / {currentMonster.HP}";
            pbarMonster.Maximum = currentMonster.HP;
            pbarMonster.Value = currentMonster.monsterCurrentHP;
        }


        private void AddExp(int exp)
        {
            player.CurrentExp += exp;

            while (player.CurrentExp >= player.RequiredExp)
            {
                player.CurrentExp -= player.RequiredExp;
                player.Level++;

                playerLevel(player.Character);

                showPlayerStats();
                showUpdateBars();

                MessageBox.Show(
                    $"Level Up!\n\nYou are now Level {player.Level}.",
                    "Level Up",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

            lblplayerLevel.Text = player.Level.ToString();

            showPlayerStats();
        }

        private void RollLoot()
        {
            int baseGold = random.Next(10, 26);

            int finalGold = baseGold * GetGoldMultiplier(currentMonster.Rarity);

            player.Gold += finalGold;

            lblGold.Text = player.Gold.ToString("N0");

            rtbEventLogs.AppendText($"\nObtained: {finalGold} Gold");


            int[] dropChance =
            {
                60, // Main
                30, // Second
                4,  // Third
                1   // Card
            };

            foreach (clsItem item in currentMonster.Loot)
            {
                if (random.Next(100) < GetDropChance(item.DropType))
                {
                    player.AddItem(item.Name, item.Icon, item.Quantity);

                    rtbEventLogs.AppendText($"\nObtained: {item.Name} x{item.Quantity}");
                }
            }

        }

        private int GetDropChance(enumMonsterDropType type)
        {
            switch (type)
            {
                case enumMonsterDropType.Main:
                    return 60;

                case enumMonsterDropType.Secondary:
                    return 30;

                case enumMonsterDropType.Tertiary:
                    return 4;

                case enumMonsterDropType.Card:
                    return 1;

                default:
                    return 0;
            }
        }

        private int GetGoldMultiplier(enumRarity rarity)
        {
            switch (rarity)
            {
                case enumRarity.Common:
                    return 1;

                case enumRarity.Uncommon:
                    return 1;

                case enumRarity.Rare:
                    return 2;

                case enumRarity.Mythical:
                    return 3;

                case enumRarity.Boss:
                    return 5;

                default:
                    return 1;
            }
        }

        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////





        private void pbCharacter_Click(object sender, EventArgs e)
        {


        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        private void label99_Click(object sender, EventArgs e)
        {

        }

        
    }
}
