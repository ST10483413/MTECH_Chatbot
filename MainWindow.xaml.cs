//mtech_Chatbot

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace mtech_Chatbot
{
    public partial class MainWindow : Window
    {
        public ArrayList reply = new ArrayList();
        public ArrayList ignore = new ArrayList();
        user_name check_name = new user_name();

        string username = string.Empty;
        int counting = 0;            // interest reminder counter
        training train_ai = new training();
        tasks manage_tasks = new tasks();

        // Task building variables
        string task_name = string.Empty;
        string task_description = string.Empty;
        string task_dueDate = string.Empty;
        string task_status = string.Empty;

        // Quiz state
        int currentQuestionIndex = 0;
        int score = 0;
        string selectedAnswer = null;
        List<Button> answerButtons;
        List<Question_in_quiz> questions;
        Quiz_Question_Load load_Quiz = new Quiz_Question_Load();

        public MainWindow()
        {
            InitializeComponent();

            // Load responses and train the AI
            new respond(reply, ignore);
            train_ai.Train();
            manage_tasks.CreateTableIfNotExists();

            // Play greeting sound
            voice_greeting greet = new voice_greeting();
            greet.greet();

            addAllButtons();
            load_Quiz.autoLoadQuiz(ref questions);
            loadQuestions();
        }

        private void chatting(object sender, RoutedEventArgs e)
        {
            chat_page.Visibility = Visibility.Visible;
            HistoryPage.Visibility = Visibility.Hidden;
            reminderPage.Visibility = Visibility.Hidden;
            LogPage.Visibility = Visibility.Hidden;
            gamePage.Visibility = Visibility.Hidden;
        }

        private void reminders(object sender, RoutedEventArgs e)
        {
            chat_page.Visibility = Visibility.Hidden;
            HistoryPage.Visibility = Visibility.Collapsed;
            reminderPage.Visibility = Visibility.Visible;
            LogPage.Visibility = Visibility.Hidden;
            gamePage.Visibility = Visibility.Hidden;
            autoLoad_task();
        }

        private void activity(object sender, RoutedEventArgs e)
        {
            chat_page.Visibility = Visibility.Hidden;
            HistoryPage.Visibility = Visibility.Hidden;
            reminderPage.Visibility = Visibility.Hidden;
            LogPage.Visibility = Visibility.Visible;
            gamePage.Visibility = Visibility.Hidden;
        }

        private void game(object sender, RoutedEventArgs e)
        {
            chat_page.Visibility = Visibility.Hidden;
            HistoryPage.Visibility = Visibility.Hidden;
            reminderPage.Visibility = Visibility.Hidden;
            LogPage.Visibility = Visibility.Hidden;
            gamePage.Visibility = Visibility.Visible;
        }

        private void exit(object sender, RoutedEventArgs e)
        {
            System.Environment.Exit(0);
        }

        // Quiz logic
        private void addAllButtons()
        {
            answerButtons = new List<Button> { optionButtonOne, optionButtonTwo, optionButtonThree, optionButtonFour };
        }

        private void buttonReset()
        {
            foreach (Button btn in answerButtons)
            {
                btn.ClearValue(Button.BackgroundProperty);
                btn.Background = Brushes.Gray;
            }
        }

        private void loadQuestions()
        {
            if (currentQuestionIndex >= questions.Count)
            {
                MessageBox.Show($"Great job! You've completed the quiz with a score of {score}.\nThe game will now reset.");
                currentQuestionIndex = 0;
                score = 0;
                selectedAnswer = null;
                loadQuestions();
                return;
            }

            var question = questions[currentQuestionIndex];
            question_asked.Text = question.Text;
            score_count.Text = "score..\n" + score;
            selectedAnswer = null;
            buttonReset();

            List<string> allAnswers = new List<string>(question.wrongAnswer) { question.correctAnswer };
            Random rnd = new Random();
            for (int i = 0; i < allAnswers.Count; i++)
            {
                int j = rnd.Next(i, allAnswers.Count);
                (allAnswers[i], allAnswers[j]) = (allAnswers[j], allAnswers[i]);
            }

            for (int i = 0; i < answerButtons.Count; i++)
                answerButtons[i].Content = allAnswers[i];
        }

        private void optionSelected(object sender, RoutedEventArgs e)
        {
            buttonReset();
            Button btn = sender as Button;
            btn.Background = Brushes.Green;
            selectedAnswer = btn.Content.ToString();
        }

        private void answerButton(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(selectedAnswer))
            {
                MessageBox.Show("Please select an answer!");
                return;
            }

            if (selectedAnswer == questions[currentQuestionIndex].correctAnswer)
                score += 5;

            currentQuestionIndex++;
            loadQuestions();
        }

        // Navigation
        private void proceed(object sender, RoutedEventArgs e)
        {
            home_grid.Visibility = Visibility.Hidden;
            username_grid.Visibility = Visibility.Visible;
        }

        private void submit_name(object sender, RoutedEventArgs e)
        {
            username = check_name.submit_name(usernames_input, chats);
            if (!string.IsNullOrEmpty(username))
            {
                username_grid.Visibility = Visibility.Hidden;
                MainPage.Visibility = Visibility.Visible;
            }
        }

        // Task reminder double‑click handler
        private void remind_append_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            ListViewItem selected = view_tasks.SelectedItem as ListViewItem;
            if (selected == null) return;

            if (int.TryParse(selected.Tag?.ToString(), out int id))
            {
                string content = selected.Content.ToString();
                if (content.ToLower().EndsWith("done"))
                    manage_tasks.delete_task(id);
                else
                    manage_tasks.update_taskStatus(id);
                autoLoad_task();
            }
        }

        private void autoLoad_task()
        {
            view_tasks.Items.Clear();
            manage_tasks.load_tasks(view_tasks);
        }

        // Chat send handler
        private void send(object sender, RoutedEventArgs e)
        {
            string rawQuestion = question.Text.Trim();
            if (string.IsNullOrWhiteSpace(rawQuestion))
            {
                error_method("ChatBot", "Please enter a question.");
                return;
            }

            string cleaned = RemoveSpecialCharacters(rawQuestion);
            error_method(username, rawQuestion);

            auto_show_interest();
            ai_check(cleaned);
        }

        private void ai_check(string questions)
        {
            if (string.IsNullOrWhiteSpace(questions))
            {
                error_method("ChatBot", "Please enter a valid question.");
                question.Clear();
                return;
            }

            string[] words = questions.ToLower().Split(new char[] { ' ', ',', '.', '?', '!', ';', ':' }, StringSplitOptions.RemoveEmptyEntries);
            bool found = false;
            string message = string.Empty;
            List<string> answers_found = new List<string>();

            // Reset task description for fresh interaction
            task_description = string.Empty;

            // Task reminder flow
            if (questions.StartsWith("add task"))
            {
                task_name = questions.Replace("add task", "").Trim();
                message = "Great, your task is added. Would you like a reminder?";
                error_method("ChatBot", message);
                question.Clear();
                return;
            }

            if (questions.StartsWith("yes, remind me in") || questions.StartsWith("yes remind me in"))
            {
                string reminder = questions.Replace("yes, remind me in", "").Trim();
                string daysStr = Regex.Replace(reminder, @"[^0-9]", "");
                if (int.TryParse(daysStr, out int days))
                {
                    DateTime due = DateTime.Now.AddDays(days);
                    task_dueDate = due.ToString("MMMM dd yyyy");
                    task_status = "pending";
                    manage_tasks.insert_task(task_name, task_description, task_dueDate, task_status);
                    error_method("ChatBot", $"Good, I will remind you in {days} days, on {task_dueDate}. View your tasks in the Reminders page.");
                }
                else
                {
                    error_method("ChatBot", "I couldn't understand the number of days. Please try again.");
                }
                question.Clear();
                return;
            }

            // Keyword matching loop
            foreach (string word in words)
            {
                if (word.Length < 3 || ignore.Contains(word)) continue;

                // Interests
                if (word == "interested")
                {
                    var interestsSet = new HashSet<string>();
                    foreach (string w in words)
                    {
                        string clean = w.ToLower().Trim();
                        clean = Regex.Replace(clean, @"[^a-zA-Z0-9\s]", "");
                        if (!ignore.Contains(clean) && clean != "interested" && clean != "and" && clean != "in" && clean.Length >= 3)
                            interestsSet.Add(clean);
                    }

                    if (interestsSet.Count > 0)
                    {
                        string filename = "interested_topic.txt";
                        bool userFound = false;
                        string interestsStr = string.Join(", ", interestsSet);

                        if (File.Exists(filename))
                        {
                            var lines = File.ReadAllLines(filename).ToList();
                            for (int i = 0; i < lines.Count; i++)
                            {
                                if (lines[i].StartsWith(username))
                                {
                                    userFound = true;
                                    string existing = lines[i].Replace(username + " interested in:", "").ToLower();
                                    var existingSet = new HashSet<string>(existing.Split(',').Select(x => x.Trim()).Where(x => x != ""));
                                    foreach (var item in interestsSet) existingSet.Add(item);
                                    lines[i] = username + " interested in: " + string.Join(", ", existingSet);
                                    File.WriteAllLines(filename, lines);
                                    message += $"Great, I added {interestsStr} to your interests. ";
                                    break;
                                }
                            }
                        }

                        if (!userFound)
                        {
                            File.AppendAllText(filename, username + " interested in: " + interestsStr + "\n");
                            message += $"Great, I will remember that you are interested in {interestsStr}. ";
                        }
                    }
                    else
                    {
                        message += "Please specify what you're interested in (e.g., 'I am interested in cybersecurity'). ";
                    }
                    found = true;
                    break;
                }

                // Match against loaded answers
                foreach (string answer in reply)
                {
                    if (answer.ToLower().Contains(word))
                    {
                        found = true;
                        if (!answers_found.Contains(answer))
                            answers_found.Add(answer);
                    }
                }
            }

            if (found && answers_found.Count > 0)
            {
                answers_found = answers_found.Distinct().ToList();
                message += string.Join("\n", answers_found);
                task_description = string.Join(" ", answers_found);
                error_method("ChatBot", message);
            }
            else
            {
                // Use ML/NLP fallback
                string response = train_ai.CheckAndLearn(questions, username);
                error_method("ChatBot", response);
            }

            question.Clear();
            // Smooth scroll to latest message
            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (chats.Items.Count > 0)
                {
                    var last = chats.Items[chats.Items.Count - 1];
                    chats.ScrollIntoView(last);
                }
            }), System.Windows.Threading.DispatcherPriority.Background);
        }

        private string RemoveSpecialCharacters(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            StringBuilder sb = new StringBuilder();
            foreach (char c in input)
            {
                if (char.IsLetterOrDigit(c) || char.IsWhiteSpace(c) || c == '\'' || c == '-')
                    sb.Append(c);
                else
                    sb.Append(' ');
            }
            return Regex.Replace(sb.ToString(), @"\s+", " ").Trim();
        }

        private void auto_show_interest()
        {
            counting++;
            if (counting % 3 == 0)
            {
                string filename = "interested_topic.txt";
                if (File.Exists(filename))
                {
                    string[] lines = File.ReadAllLines(filename);
                    foreach (string line in lines)
                    {
                        if (line.StartsWith(username))
                        {
                            int idx = line.IndexOf("interested in:");
                            if (idx >= 0)
                            {
                                string interests = line.Substring(idx + 14).Trim();
                                error_method("ChatBot", "Just a reminder, you are interested in " + interests);
                            }
                            break;
                        }
                    }
                }
            }
        }

        // Unified chat display
        private void error_method(string name, string message)
        {
            Border msgBorder = new Border
            {
                Margin = new Thickness(0, 2, 0, 2),
                Padding = new Thickness(5, 3, 5, 3),
                CornerRadius = new CornerRadius(5)
            };

            if (name.ToLower().Contains("chatbot") || name.ToLower().Contains("chat"))
            {
                msgBorder.Background = new SolidColorBrush(Color.FromRgb(240, 248, 255));
                msgBorder.BorderBrush = new SolidColorBrush(Color.FromRgb(173, 216, 230));
            }
            else
            {
                msgBorder.Background = new SolidColorBrush(Color.FromRgb(245, 245, 245));
                msgBorder.BorderBrush = new SolidColorBrush(Color.FromRgb(211, 211, 211));
            }
            msgBorder.BorderThickness = new Thickness(1);

            TextBlock textBlock = new TextBlock
            {
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(2)
            };

            Brush nameColor = (name.ToLower().Contains("chatbot") || name.ToLower().Contains("chat")) ?
                              Brushes.DarkBlue : Brushes.DarkGreen;

            textBlock.Inlines.Add(new Run
            {
                Text = name + ": ",
                Foreground = nameColor,
                FontWeight = FontWeights.Bold
            });
            textBlock.Inlines.Add(new Run
            {
                Text = message,
                Foreground = Brushes.Black
            });

            msgBorder.Child = textBlock;
            chats.Items.Add(msgBorder);
        }
    }
}