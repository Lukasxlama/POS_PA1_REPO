using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.VisualBasic;
using NetworkLib;
using WpfChatSharedResources;

namespace WpfChatClient
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public string UserName;
        private string Password;
        public bool loggedIn = false;
        Transfer<Message> t;
        public LoginWindow(Transfer<Message> t)
        {
            InitializeComponent();
            this.t = t;
            switchToLogin();
        }

        public void loginMessageRecieved(LoginMessage loginMsg)
        {
            if (loginMsg != null)
            {
                if (loginMsg.success)
                {
                    loggedIn = true;
                    Close();
                }
                else
                {
                    MessageBox.Show("Login nicht erfolgreich.");
                }
            }
        }

        public void registerMessageRecieved(RegisterMessage regMsg) {
            if (regMsg != null)
            {
                if (regMsg.success)
                {
                    switchToLogin();
                    MessageBox.Show("Registration successful!");
                }
                else
                {
                    MessageBox.Show("Registrierung nicht erfolgreich. Fehler: \n" + regMsg.errorMessage);
                }
            }
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            UserName = UsernameBox.Text;
            if (string.IsNullOrWhiteSpace(UserName))
            {
                MessageBox.Show("Please enter a username.");
                return;
            }

            Password = PasswordBox.Password;
            if (string.IsNullOrWhiteSpace(Password))
            {
                MessageBox.Show("Please enter a password.");
                return;
            }

            LoginMessage payload = new LoginMessage
            {
                name = UserName,
                password = Password
            };

            string json = JsonSerializer.Serialize(payload);

            t.Send(new Message
            {
                Type = MessageType.LoginMessage,
                JsonPayload = json
            });
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            UserName = UsernameBox.Text;
            if (string.IsNullOrWhiteSpace(UserName))
            {
                MessageBox.Show("Please enter a username.");
                return;
            }

            Password = PasswordBox.Password;
            if (string.IsNullOrWhiteSpace(Password))
            {
                MessageBox.Show("Please enter a password.");
                return;
            }

            string passwordRepeat = PasswordRepeatBox.Password;
            if (string.IsNullOrWhiteSpace(passwordRepeat))
            {
                MessageBox.Show("Please repeat your password.");
                return;
            }

            if(Password != passwordRepeat)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            RegisterMessage payload = new RegisterMessage
            {
                name = UserName,
                password = Password
            };

            string json = JsonSerializer.Serialize(payload);

            t.Send(new Message
            {
                Type = MessageType.RegisterMessage,
                JsonPayload = json
            });
        }

        private void SwitchButton_Click(object sender, RoutedEventArgs e)
        {
            switchMode();
        }

        private void switchMode()
        {
            if ((string)header.Text == "Login")
            {
                switchToRegister();
            }
            else
            {
                switchToLogin();
            }
        }

        private void switchToRegister() {
            header.Text = "Register";
            actionButton.Content = "Register";
            extraText.Text = "Already have an account?";
            switchButton.Content = "-> Login";
            PasswordRepeatBox.Visibility = Visibility.Visible;
            repeatLabel.Visibility = Visibility.Visible;
            actionButton.Click += RegisterButton_Click;
            actionButton.Click -= LoginButton_Click;
        }

        private void switchToLogin()
        {
            header.Text = "Login";
            actionButton.Content = "Login";
            extraText.Text = "Don't have an account´yet?";
            switchButton.Content = "-> Register";
            PasswordRepeatBox.Visibility = Visibility.Collapsed;
            repeatLabel.Visibility = Visibility.Collapsed;
            actionButton.Click += LoginButton_Click;
            actionButton.Click -= RegisterButton_Click;
        }
    }
}
