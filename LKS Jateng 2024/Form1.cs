using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LKS_Jateng_2024
{
    public partial class Form1 : Form
    {
        EsemkaVoteEntities database = new EsemkaVoteEntities();
        public Form1()
        {
            InitializeComponent();
            panel1.AutoScroll = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.DataSource = database.VotingHeaders.ToList();
            comboBox1.DisplayMember = "Name";
            comboBox1.ValueMember = "Id";

            comboBox1.Text = "";
          
        }

        private void desc()
        {
            label2.Text = comboBox1.Text;
            var desc = database.VotingHeaders.Where(f => f.Name == comboBox1.Text).FirstOrDefault();
            string folder = @"C:\Users\SMK TUNAS HARAPAN\OneDrive\Dokumen\LKS IT SOFTWARE\latihan\2\Soal\ITSSFB Prov 2024\ITSSFB\D1 - Desktop 1\assets\";
            if (desc != null)
            {
                label3.Text = $"{desc.Description}";
            }
            else
            {
                return;
            }

            if (int.TryParse(comboBox1.SelectedValue.ToString(), out int select)) 
            {
                if(select == 1)
                {

                    var mostData = database.VotingDetails
                                     .Where(f => f.VotingCandidate.VotingHeaderId == 1)
                                     .GroupBy(f => f.VotedCandidateId)
                                     .Select(f => new { Voting = f.Key, Count = f.Count() })
                                     .OrderByDescending(f => f.Count)
                                     .FirstOrDefault();

                    var totalVotes = database.VotingDetails
                        .Where(f => f.VotingCandidate.VotingHeaderId == 1)
                        .Count();

                    var candidatename = database.VotingCandidates.Where(f => f.Id == mostData.Voting).Select(f => f.Employee.Name).FirstOrDefault();
                    var candidatephoto = database.VotingCandidates.Where(f => f.Id == mostData.Voting).Select(f => f.Employee.Photo).FirstOrDefault();

                    string Photofull = Path.Combine(folder, candidatephoto);
                    if(File.Exists(Photofull))
                    {
                        pictureBox1.Image = null;
                        using (var stream = new FileStream(Photofull, FileMode.Open, FileAccess.Read))
                        {
                            pictureBox1.Image = Image.FromStream(stream);
                        }
                    }
                    
                    var vote = database.VotingDetails.Where(f => f.VotingCandidate.VotingHeaderId == select)
                        .GroupBy(f => f.Employee.Division.Name)
                        .Select(f => new { DivisionName = f.Key, VoteCount = f.Count(x => x.Employee.DivisionId == 1 || x.Employee.DivisionId == 2 || x.Employee.DivisionId == 3), Presentage = Math.Round((double)f.Count(x => x.Employee.DivisionId == 1 || x.Employee.DivisionId == 2 || x.Employee.DivisionId == 3) / totalVotes * 100) + "%" })
                        .OrderByDescending(f => f.VoteCount)
                        .ToList();
                    dataGridView1.DataSource = vote;
                    label4.Text = candidatename;

                    double presentage = (double)mostData.Count / (double)totalVotes * 100;
              
                    label6.Text = presentage.ToString("F1") + "%";
                    label7.Text = $"({mostData.Count} / {totalVotes})";

                    var reasons = database.VotingDetails.Where(f => f.VotingCandidate.VotingHeaderId == select).Select(f => f.Reason).ToList();

                    panel1.Controls.Clear();

                    int groupIndex = 0;
                   
                    for (int i = 0; i < reasons.Count; i++)
                    {
                        if (reasons[i] == null)
                            continue;
                        GroupBox group = new GroupBox();
                        group.Width = 250;
                        group.Height = 80;
                        group.Location = new Point(10 + (groupIndex * 260), 10 );

                        Label label = new Label();
                        label.Text = reasons[i];
                        label.AutoSize = false;
                        label.Width = 240;
                        label.Location = new Point(5, 20);

                        group.Controls.Add(label);
                        panel1.Controls.Add(group);
                        groupIndex++;
                    }
                }

                if (select == 2)
                {
                    var votingService = new VoteCount(database);
                    int votingHeaderId = 2;
                    var result = votingService.GetVotingResultsWithName(votingHeaderId);

                    var mostData = database.VotingDetails
                       .Where(f => f.VotingCandidate.VotingHeaderId == 2)
                       .GroupBy(f => f.VotedCandidateId)
                       .Select(f => new { Voting = f.Key, Count = f.Count() })
                       .OrderByDescending(f => f.Count)
                       .FirstOrDefault();

                    var totalVotes = database.VotingDetails
                        .Where(f => f.VotingCandidate.VotingHeaderId == 2)
                        .Count();

                    var candidatephoto = database.VotingCandidates.Where(f => f.Id == mostData.Voting).Select(f => f.Employee.Photo).FirstOrDefault();

                    string Photofull = Path.Combine(folder, candidatephoto);
                    if (File.Exists(Photofull))
                    {
                        pictureBox1.Image = null;
                        using (var stream = new FileStream(Photofull, FileMode.Open, FileAccess.Read))
                        {
                            pictureBox1.Image = Image.FromStream(stream);
                        }
                    }
                    double presentage = (double)mostData.Count / (double)totalVotes * 100;

                    var vote = database.VotingDetails.Where(f => f.VotingCandidate.VotingHeaderId == select)
                             .GroupBy(f => f.Employee.Division.Name)
                             .Select(f => new { DivisionName = f.Key, VoteCount = f.Count(x => x.Employee.DivisionId == 1 || x.Employee.DivisionId == 2 || x.Employee.DivisionId == 3), Presentage = Math.Round((double)f.Count(x => x.Employee.DivisionId == 1 || x.Employee.DivisionId == 2 || x.Employee.DivisionId == 3) / totalVotes * 100,2) + "%" })
                             .ToList();
                    dataGridView1.DataSource = vote;

                    var reasons = database.VotingDetails.Where(f => f.VotingCandidate.VotingHeaderId == select).Select(f => f.Reason).ToList();

                    panel1.Controls.Clear();

                    int groupIndex = 0;
                    for (int i = 0; i < reasons.Count; i++)
                    {
                        if (reasons[i] == null)
                            continue;
                        GroupBox group = new GroupBox();
                        group.Width = 250;
                        group.Height = 80;
                        group.Location = new Point(10 + (groupIndex * 260), 10);

                        Label label = new Label();
                        label.Text = reasons[i];
                        label.AutoSize = false;
                        label.Width = 240;
                        label.Location = new Point(5, 20);

                        group.Controls.Add(label);
                        panel1.Controls.Add(group);
                        groupIndex++;
                    }

                    label6.Text = presentage.ToString("F1") + "%";
                    label4.Text = result.CandidateName;
                    label7.Text = $"({result.MostVotes} / {result.TotalVotes})";
                }

                if (select == 3)
                {
                    MessageBox.Show("Belum ada data");
                }

                if (select == 4)
                {
                    MessageBox.Show("Belum ada data");
                }
            }
        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(comboBox1.Text != null)
            {
                desc();
            } else
            {
                return;
            }
        }
    }
}
