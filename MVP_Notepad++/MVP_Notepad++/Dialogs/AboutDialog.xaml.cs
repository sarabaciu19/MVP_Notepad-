#nullable enable
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace NotepadPlusPlus.Dialogs
{
    public partial class AboutDialog : Window
    {
        public AboutDialog()
        {
            InitializeComponent();

            // Set content programmatically to avoid name binding issues
            this.Loaded += AboutDialog_Loaded;
        }

        private void AboutDialog_Loaded(object sender, RoutedEventArgs e)
        {
            // Find controls by name and set their content
            var studentNameText = this.FindName("StudentNameText") as TextBlock;
            var groupText = this.FindName("GroupText") as TextBlock;
            var emailText = this.FindName("EmailText") as TextBlock;

            if (studentNameText != null)
                studentNameText.Text = "Your Name Here";

            if (groupText != null)
                groupText.Text = "Your Group Here";

            if (emailText != null)
            {
                emailText.Text = "your.email@institution.edu";
                emailText.Cursor = System.Windows.Input.Cursors.Hand;
                emailText.MouseLeftButtonUp += (s, args) =>
                {
                    try
                    {
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = "mailto:your.email@institution.edu",
                            UseShellExecute = true
                        });
                    }
                    catch
                    {
                        System.Windows.Clipboard.SetText("your.email@institution.edu");
                        MessageBox.Show("Email address copied to clipboard", "Email",
                                       MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                };
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}