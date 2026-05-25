using System.Windows.Forms;

namespace Library
{
    public static class FormNavigator
    {
        public static void Open(Form currentForm, Form nextForm)
        {
            nextForm.StartPosition = FormStartPosition.Manual;
            nextForm.Location = currentForm.Location;
            nextForm.Owner = currentForm;

            currentForm.Hide();
            nextForm.Show();
        }

        public static DialogResult OpenDialog(Form currentForm, Form dialogForm)
        {
            dialogForm.StartPosition = FormStartPosition.Manual;
            dialogForm.Location = currentForm.Location;
            dialogForm.Owner = currentForm;

            return dialogForm.ShowDialog();
        }
    }
}