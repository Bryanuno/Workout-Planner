using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace WorkoutPlanner
{
    public partial class WorkoutPlanner : Form
    {
        private List<Workout> workouts = new List<Workout>();
        private ListBox listBox;
        private TextBox nameBox, setsBox, repsBox;
        private Button addBtn, delBtn;

        public WorkoutPlanner()
        {
            InitializeComponent();
            listBox = new ListBox { Top = 10, Left = 10, Width = 300, Height = 180 };
            nameBox = new TextBox { Top = 200, Left = 80, Width = 150 };
            setsBox = new TextBox { Top = 230, Left = 80, Width = 50 };
            repsBox = new TextBox { Top = 230, Left = 150, Width = 50 };
            addBtn = new Button { Text = "Add", Top = 260, Left = 80 };
            delBtn = new Button { Text = "Delete", Top = 260, Left = 150 };

            addBtn.Click += (s, e) =>
            {
                workouts.Add(new Workout { Name = nameBox.Text, Sets = setsBox.Text, Reps = repsBox.Text });
                listBox.Items.Add($"{nameBox.Text} ({setsBox.Text}x{repsBox.Text})");
                nameBox.Text = setsBox.Text = repsBox.Text = "";
            };
            delBtn.Click += (s, e) =>
            {
                if (listBox.SelectedIndex != -1)
                {
                    workouts.RemoveAt(listBox.SelectedIndex);
                    listBox.Items.RemoveAt(listBox.SelectedIndex);
                }
            };

            Controls.Add(new Label { Text = "Exercise:", Top = 200, Left = 10 });
            Controls.Add(nameBox);
            Controls.Add(new Label { Text = "Sets:", Top = 230, Left = 10 });
            Controls.Add(setsBox);
            Controls.Add(new Label { Text = "Reps:", Top = 230, Left = 110 });
            Controls.Add(repsBox);
            Controls.Add(listBox);
            Controls.Add(addBtn);
            Controls.Add(delBtn);
            Width = 340; Height = 330;
            Text = "Workout Planner";
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new WorkoutPlanner());
        }
        public class Workout { public string Name, Sets, Reps; }
    }
}