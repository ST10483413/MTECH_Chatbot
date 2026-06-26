//mtech_Chatbot

using Microsoft.ML;
using Microsoft.ML.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace mtech_Chatbot
{
    public class training
    {
        private MLContext mlContext = new MLContext();
        private ITransformer model;
        private PredictionEngine<TrainingData, AnswerPrediction> predictionEngine;

        private ArrayList reply = new ArrayList();
        private ArrayList ignore = new ArrayList();

        public class TrainingData
        {
            public string Question { get; set; }
            public string Answer { get; set; }
        }

        public class AnswerPrediction
        {
            [ColumnName("PredictedLabel")]
            public string PredictedAnswer { get; set; }
            public float[] Score { get; set; }
        }

        public void Train()
        {
            // Load answers and stop‑words
            new respond(reply, this.ignore);
            var answers = reply.Cast<string>().ToList();
            var ignoreList = this.ignore.Cast<string>().ToList();

            // TODO: Replace with a proper dataset of question‑answer pairs.
            // Currently using the answer itself as both feature and label,
            // which will NOT generalise to real user questions.
            var trainingData = new List<TrainingData>();
            for (int i = 0; i < answers.Count; i++)
            {
                string clean = CleanText(answers[i], ignoreList);
                trainingData.Add(new TrainingData { Question = clean, Answer = answers[i] });
            }

            var dataView = mlContext.Data.LoadFromEnumerable(trainingData);

            var pipeline = mlContext.Transforms.Conversion
                .MapValueToKey("Label", "Answer")
                .Append(mlContext.Transforms.Text.FeaturizeText("Features", "Question"))
                .Append(mlContext.MulticlassClassification.Trainers
                    .SdcaMaximumEntropy("Label", "Features"))
                .Append(mlContext.Transforms.Conversion
                    .MapKeyToValue("PredictedLabel", "PredictedLabel"));

            model = pipeline.Fit(dataView);
            mlContext.Model.Save(model, dataView.Schema, "nlp_model.zip");
            predictionEngine = mlContext.Model.CreatePredictionEngine<TrainingData, AnswerPrediction>(model);
        }

        public void LoadModel()
        {
            if (File.Exists("nlp_model.zip"))
            {
                DataViewSchema schema;
                model = mlContext.Model.Load("nlp_model.zip", out schema);
                predictionEngine = mlContext.Model.CreatePredictionEngine<TrainingData, AnswerPrediction>(model);
            }
        }

        private string CleanText(string text, List<string> ignoreWords)
        {
            string clean = text.ToLower();
            foreach (string word in ignoreWords)
                clean = clean.Replace(word, "");
            clean = new string(clean.Where(c => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c)).ToArray());
            return System.Text.RegularExpressions.Regex.Replace(clean, @"\s+", " ").Trim();
        }

        public string CheckAndLearn(string userInput, string username = "user")
        {
            if (string.IsNullOrWhiteSpace(userInput) || userInput.Split(' ').Length < 2)
                return "I'm sorry, I don't understand that. Could you rephrase your question?";

            string message = string.Empty;
            bool found = false;
            ArrayList found_answers = new ArrayList();
            ArrayList ai_answers = reply;
            ArrayList ignoreList = this.ignore;

            // 1. Try ML prediction
            if (predictionEngine != null)
            {
                var prediction = predictionEngine.Predict(new TrainingData { Question = userInput });
                if (!string.IsNullOrEmpty(prediction.PredictedAnswer))
                {
                    foreach (string answer in ai_answers)
                    {
                        if (answer.ToLower() == prediction.PredictedAnswer.ToLower())
                        {
                            found_answers.Add(prediction.PredictedAnswer);
                            found = true;
                            break;
                        }
                    }
                }
            }

            // 2. Fallback to keyword matching
            if (!found)
            {
                string[] words = userInput.ToLower().Split(new char[] { ' ', ',', '.', '?', '!', ';', ':' }, StringSplitOptions.RemoveEmptyEntries);
                bool interestHandled = false;

                for (int i = 0; i < words.Length; i++)
                {
                    string word = words[i];

                    // Interest handling
                    if (word == "interested")
                    {
                        interestHandled = true;
                        var currentInterests = new HashSet<string>();
                        foreach (string w in words)
                        {
                            string clean = w.ToLower().Trim();
                            clean = System.Text.RegularExpressions.Regex.Replace(clean, @"[^a-zA-Z0-9\s]", "");
                            if (!ignoreList.Contains(clean) && clean != "interested" && clean != "and" && clean != "in" && clean.Length >= 3)
                                currentInterests.Add(clean);
                        }

                        string interestsStr = string.Join(", ", currentInterests);
                        if (currentInterests.Count > 0)
                        {
                            string filename = "interested_topic.txt";
                            bool userFound = false;
                            if (File.Exists(filename))
                            {
                                var lines = File.ReadAllLines(filename).ToList();
                                for (int j = 0; j < lines.Count; j++)
                                {
                                    if (lines[j].StartsWith(username))
                                    {
                                        userFound = true;
                                        string existing = lines[j].Replace(username + " interested in:", "").ToLower();
                                        var existingSet = new HashSet<string>(existing.Split(',').Select(x => x.Trim()).Where(x => x != ""));
                                        foreach (var item in currentInterests) existingSet.Add(item);
                                        lines[j] = username + " interested in: " + string.Join(", ", existingSet);
                                        File.WriteAllLines(filename, lines);
                                        found_answers.Add("great, i added " + interestsStr + " to your interests");
                                        break;
                                    }
                                }
                            }
                            if (!userFound)
                            {
                                File.AppendAllText(filename, username + " interested in: " + interestsStr + "\n");
                                found_answers.Add("great, i will remember that you are interested in " + interestsStr);
                            }
                        }
                        else
                        {
                            found_answers.Add("Please specify what you're interested in (e.g., 'I am interested in cybersecurity')");
                        }
                        found = true;
                        break;
                    }

                    // Skip ignored or very short words
                    if (ignoreList.Contains(word) || word.Length < 3)
                        continue;

                    // Keyword matching in answers
                    foreach (string answer in ai_answers)
                    {
                        if (answer.ToLower().Contains(word))
                        {
                            found = true;
                            if (!found_answers.Contains(answer))
                                found_answers.Add(answer);
                        }
                    }
                }
            }

            // 3. If still nothing, learn from unknown question
            if (!found || found_answers.Count == 0)
            {
                string learnFile = "learned_questions.txt";
                string unknownFile = "unknown_questions.txt";

                bool alreadyLearned = false;
                if (File.Exists(learnFile))
                {
                    var lines = File.ReadAllLines(learnFile);
                    alreadyLearned = lines.Any(l => l.StartsWith(userInput.ToLower()));
                }

                if (!alreadyLearned)
                {
                    File.AppendAllText(unknownFile, userInput + "|" + username + "|" + DateTime.Now + "\n");
                    string context = ExtractContextAnswer(userInput, ai_answers);
                    if (!string.IsNullOrEmpty(context))
                    {
                        File.AppendAllText(learnFile, userInput.ToLower() + "|" + context + "\n");
                        found_answers.Add(context);
                        found = true;
                    }
                }

                if (!found)
                    message = "I didn't quite understand that. Could you please rephrase your question?";
            }

            // Build final response
            if (found && found_answers.Count > 0)
            {
                message = string.Join("\n           and ", found_answers.Cast<string>());
            }
            else if (string.IsNullOrEmpty(message))
            {
                string[] fallback = {
                    "I'm sorry, I don't understand that. Could you rephrase your question?",
                    "I didn't quite get that. Try asking about cyber security topics.",
                    "Hmm, I'm not sure how to respond to that. Can you ask something else?",
                    "I couldn't find an answer for that. Please ask about programming, security, or technology.",
                    "My apologies, I don't have information on that topic yet."
                };
                message = fallback[new Random().Next(fallback.Length)];
            }

            return message;
        }

        private string ExtractContextAnswer(string userInput, ArrayList ai_answers)
        {
            string[] words = userInput.ToLower().Split(' ');
            foreach (string word in words)
            {
                if (word.Length > 3)
                {
                    foreach (string answer in ai_answers)
                    {
                        if (answer.ToLower().Contains(word))
                            return answer;
                    }
                }
            }
            return string.Empty;
        }
    }
}