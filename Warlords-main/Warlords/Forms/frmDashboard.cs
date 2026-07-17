using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Warlords.Enum;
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
            }
            else
            {
                pnlmonsterInfo.Show();

                showMonsterStats();

                btnOp1.Visible = true;
                btnOp2.Visible = true;
                btnOp3.Visible = true;
                btnOp4.Visible = true;
            }
        }

        ///////////////////// MONSTER GENERATION /////////////////////
        private int GenerateMonsterLevel(int playerLevel)
        {
            int roll = random.Next(1, 101);
            int level;

            if (roll <= 30)
                level = playerLevel;
            else if (roll <= 55)
                level = playerLevel + RandomSign() * 1;
            else if (roll <= 75)
                level = playerLevel + RandomSign() * 2;
            else if (roll <= 90)
                level = playerLevel + RandomSign() * 3;
            else if (roll <= 97)
                level = playerLevel + RandomSign() * 4;
            else
                level = playerLevel + RandomSign() * 5;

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
                case clsEnumRarity.Common:
                    rtbEventLogs.SelectionColor = Color.Black;
                    rtbEventLogs.SelectionFont = new Font(rtbEventLogs.Font, FontStyle.Bold);
                    break;

                case clsEnumRarity.Uncommon:
                    rtbEventLogs.SelectionColor = Color.LimeGreen;
                    rtbEventLogs.SelectionFont = new Font(rtbEventLogs.Font, FontStyle.Bold);
                    break;

                case clsEnumRarity.Rare:
                    rtbEventLogs.SelectionColor = Color.MediumOrchid;
                    rtbEventLogs.SelectionFont = new Font(rtbEventLogs.Font, FontStyle.Bold);
                    break;

                case clsEnumRarity.Mythical:
                    rtbEventLogs.SelectionColor = Color.Orange;
                    rtbEventLogs.SelectionFont = new Font(rtbEventLogs.Font, FontStyle.Bold);
                    break;

                case clsEnumRarity.Boss:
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

        private clsEnumRarity GenerateMonsterRarity()
        {
            int roll = random.Next(1, 101);

            if (roll <= 60)
                return clsEnumRarity.Common;

            if (roll <= 85)
                return clsEnumRarity.Uncommon;

            if (roll <= 95)
                return clsEnumRarity.Rare;

            if (roll <= 99)
                return clsEnumRarity.Mythical;

            return clsEnumRarity.Boss;
        }

        private int GetRarityValue(clsEnumRarity rarity)
        {
            switch (rarity)
            {
                case clsEnumRarity.Common:
                    return 1;

                case clsEnumRarity.Uncommon:
                    return 2;

                case clsEnumRarity.Rare:
                    return 3;

                case clsEnumRarity.Mythical:
                    return 4;

                case clsEnumRarity.Boss:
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
            pbClose.Size = new Size(30, 30);
            pbClose.Location = new Point(pbClose.Left - 1, pbClose.Top - 1);
        }

        private void pbClose_MouseLeave(object sender, EventArgs e)
        {
            pbClose.Size = new Size(26, 26);
            pbClose.Location = new Point(pbClose.Left + 1, pbClose.Top + 1);
        }


        ///////////////////////// CHARACTER LEVEL FORMULA /////////////////////////
        private void playerLevel(clsCharacter character)
        {
            player.playerAttack = player.Character.Attack + (player.Level * player.Character.growthAttack);
            player.playerDefense = player.Character.Defense + (player.Level * player.Character.growthDefense);
            player.playerMana = player.Character.Mana + (player.Level * player.Character.growthMana);
            player.playerSpeed = player.Character.Speed + (player.Level * player.Character.growthSpeed);
            player.playerHP = player.Character.HP + (player.Level * 5 * player.Character.growthHP);
            player.playerDamageTyoe = character.DamageType;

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
            if (index >= player.Character.Skills.Count)
                return;

            clsSkills skill = player.Character.Skills[index];

            //rtbEventLogs.Clear(); // Clear EventLogs

            float rawDamage = player.playerAttack * skill.Damage;
            float mitigation = currentMonster.Defense / (currentMonster.Defense + 100f);
            float damage = rawDamage * (1f - mitigation);

            if (damage < 1)
                damage = 1;

            currentMonster.monsterCurrentHP -= (int)damage;

            if (currentMonster.monsterCurrentHP <= 0)
            {
                currentMonster.monsterCurrentHP = 0;

                int exp = ComputeExp();

                AddExp(exp);

                inBattle = false;

                showMonsterStats();

                rtbEventLogs.AppendText($"\nYou used {skill.Name}!");
                rtbEventLogs.AppendText($"\n{currentMonster.Name} was defeated!");
                rtbEventLogs.AppendText($"\nYou gained {exp} EXP!");

                UpdateBattleUI();

                return;
            }

            showMonsterStats();

            btnOp1.Enabled = false;
            btnOp2.Enabled = false;
            btnOp3.Enabled = false;
            btnOp4.Enabled = false;

            tmrMonsterAttack.Start();

        }

        private void MonsterAttack()
        {
            //rtbEventLogs.Clear(); // Clear Event Logs

            if (!inBattle)
                return;

            clsSkills skill = currentMonster.Skills[random.Next(currentMonster.Skills.Count)];

            float rawDamage = currentMonster.Attack * skill.Damage;
            float mitigation = player.playerDefense / (player.playerDefense + 100f);
            float damage = rawDamage * (1f - mitigation);

            if (damage < 1)
                damage = 1;

            player.playerCurrentHP -= (int)damage;

            if (player.playerCurrentHP < 0)
                player.playerCurrentHP = 0;

            showUpdateBars();
            showPlayerStats();

            rtbEventLogs.AppendText($"\n{currentMonster.Name} used {skill.Name}!");
            rtbEventLogs.AppendText($"\nYou received {Math.Round(damage)} damage.");
            rtbEventLogs.AppendText($"\n");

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

        private void tmrMonsterAttack_Tick(object sender, EventArgs e)
        {
            tmrMonsterAttack.Stop();

            if (!inBattle)
                return;

            MonsterAttack();

            btnOp1.Enabled = true;
            btnOp2.Enabled = true;
            btnOp3.Enabled = true;
            btnOp4.Enabled = true;
        }


        private float GetRarityMultiplier(clsEnumRarity rarity)
        {
            switch (rarity)
            {
                case clsEnumRarity.Common:
                    return 2f;

                case clsEnumRarity.Uncommon:
                    return 4f;

                case clsEnumRarity.Rare:
                    return 6f;

                case clsEnumRarity.Mythical:
                    return 8f;

                case clsEnumRarity.Boss:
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
            lblmonsterLoot.Text = currentMonster.Loot.ToString();
            lblmonsterLevel.Text = currentMonster.Level.ToString();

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

        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////





        private void pbCharacter_Click(object sender, EventArgs e)
        {


        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        
    }
}
