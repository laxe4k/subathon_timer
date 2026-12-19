
using System;
using System.Globalization;
using System.Windows.Forms;
using System.Drawing;

public class CPHInline
{
    [System.STAThread]
    public bool Execute()
    {
        long secondsToAdd = 0;

        using (Form form = new Form())
        {
            form.Text = "Subathon - Ajouter du temps";
            form.Size = new Size(430, 250);
            form.StartPosition = FormStartPosition.CenterScreen;
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.MaximizeBox = false;
            form.MinimizeBox = false;
            form.TopMost = true;

            Label title = new Label();
            title.Text = "Combien de temps souhaitez-vous ajouter ?";
            title.SetBounds(20, 20, 380, 30);

            NumericUpDown hours = new NumericUpDown();
            hours.SetBounds(25, 75, 100, 35);
            hours.Maximum = 999;
            hours.Font = new Font("Segoe UI", 14);

            NumericUpDown minutes = new NumericUpDown();
            minutes.SetBounds(155, 75, 100, 35);
            minutes.Maximum = 59;
            minutes.Font = new Font("Segoe UI", 14);

            NumericUpDown seconds = new NumericUpDown();
            seconds.SetBounds(285, 75, 100, 35);
            seconds.Maximum = 59;
            seconds.Font = new Font("Segoe UI", 14);

            Label hoursLabel = new Label();
            hoursLabel.Text = "Heures";
            hoursLabel.SetBounds(25, 110, 100, 25);

            Label minutesLabel = new Label();
            minutesLabel.Text = "Minutes";
            minutesLabel.SetBounds(155, 110, 100, 25);

            Label secondsLabel = new Label();
            secondsLabel.Text = "Secondes";
            secondsLabel.SetBounds(285, 110, 100, 25);

            Button cancel = new Button();
            cancel.Text = "Annuler";
            cancel.SetBounds(190, 165, 95, 35);
            cancel.DialogResult = DialogResult.Cancel;

            Button confirm = new Button();
            confirm.Text = "Ajouter";
            confirm.SetBounds(290, 165, 95, 35);

            confirm.Click += (sender, e) =>
            {
                secondsToAdd =
                    (long)hours.Value * 3600 +
                    (long)minutes.Value * 60 +
                    (long)seconds.Value;

                if (secondsToAdd <= 0)
                {
                    MessageBox.Show(
                        "La durée doit être supérieure à zéro.",
                        "Durée invalide",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                form.DialogResult = DialogResult.OK;
                form.Close();
            };

            form.Controls.Add(title);
            form.Controls.Add(hours);
            form.Controls.Add(minutes);
            form.Controls.Add(seconds);
            form.Controls.Add(hoursLabel);
            form.Controls.Add(minutesLabel);
            form.Controls.Add(secondsLabel);
            form.Controls.Add(cancel);
            form.Controls.Add(confirm);

            form.AcceptButton = confirm;
            form.CancelButton = cancel;

            if (form.ShowDialog() != DialogResult.OK)
                return false;
        }

        // --------------------------------
        // APPLICATION DU TEMPS
        // --------------------------------

        bool paused = CPH.GetGlobalVar<bool>(
            "SubathonPaused", true
        );

        if (paused)
        {
            long remaining = CPH.GetGlobalVar<long>(
                "SubathonPausedRemaining", true
            );

            CPH.SetGlobalVar(
                "SubathonPausedRemaining",
                remaining + secondsToAdd,
                true
            );
        }
        else
        {
            string value = CPH.GetGlobalVar<string>(
                "SubathonTime", true
            );

            if (!DateTimeOffset.TryParse(
                value,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTimeOffset endTime))
                return false;

            DateTimeOffset now = DateTimeOffset.Now;

            if (endTime < now)
                endTime = now;

            endTime = endTime.AddSeconds(secondsToAdd);

            CPH.SetGlobalVar(
                "SubathonTime",
                endTime.ToString("O"),
                true
            );
        }

        CPH.LogInfo(
            $"Subathon : {secondsToAdd} secondes ajoutées."
        );

        return true;
    }
}
