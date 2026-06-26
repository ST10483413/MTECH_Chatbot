/*mtech_Chatbot

namespace mtech_Chatbot
{
    internal class user_name
    {
    }
}*/
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace mtech_Chatbot
{
    public class user_name
    {
        public string submit_name(TextBox user_name, ListView chats)
        {
            string filename = "user_names.txt";

            // Auto-create the file if it doesn't exist
            try
            {
                if (!File.Exists(filename))
                {
                    File.AppendAllText(filename, "auto_create\n");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error accessing user data file: " + ex.Message);
                return string.Empty;
            }

            string name = user_name.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                error_method("ChatBot", "Please enter a valid username.", chats);
                return string.Empty;
            }

            bool found = check_name(name);

            try
            {
                if (!found)
                {
                    File.AppendAllText(filename, name + "\n");
                    error_method("ChatBot", "Hey " + name + ", welcome to AI cybersecurity", chats);
                }
                else
                {
                    error_method("ChatBot", "Hey " + name + ", welcome back, how can I help you today?", chats);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating user data: " + ex.Message);
            }

            return name;
        }

        private bool check_name(string name)
        {
            string filename = "user_names.txt";
            bool found_name = false;

            try
            {
                if (File.Exists(filename))
                {
                    string[] names = File.ReadAllLines(filename);
                    foreach (string existing in names)
                    {
                        if (existing.Trim().ToLower() == name.ToLower())
                        {
                            found_name = true;
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error reading user data: " + ex.Message);
            }

            return found_name;
        }

        // Displays a formatted message in the chat ListView
        private void error_method(string name, string message, ListView chats)
        {
            Border messageBorder = new Border
            {
                Margin = new Thickness(0, 2, 0, 2),
                Padding = new Thickness(5, 3, 5, 3),
                CornerRadius = new CornerRadius(5)
            };

            // Colour code based on sender
            if (name.ToLower().Contains("chatbot") || name.ToLower().Contains("chat"))
            {
                messageBorder.Background = new SolidColorBrush(Color.FromRgb(240, 248, 255));
                messageBorder.BorderBrush = new SolidColorBrush(Color.FromRgb(173, 216, 230));
            }
            else
            {
                messageBorder.Background = new SolidColorBrush(Color.FromRgb(245, 245, 245));
                messageBorder.BorderBrush = new SolidColorBrush(Color.FromRgb(211, 211, 211));
            }
            messageBorder.BorderThickness = new Thickness(1);

            TextBlock messageText = new TextBlock
            {
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(2)
            };

            Brush nameColor = (name.ToLower().Contains("chatbot") || name.ToLower().Contains("chat")) ?
                              Brushes.DarkBlue : Brushes.DarkGreen;

            messageText.Inlines.Add(new Run
            {
                Text = name + ": ",
                Foreground = nameColor,
                FontWeight = FontWeights.Bold
            });
            messageText.Inlines.Add(new Run
            {
                Text = message,
                Foreground = Brushes.Black
            });

            messageBorder.Child = messageText;
            chats.Items.Add(messageBorder);
        }
    }
}