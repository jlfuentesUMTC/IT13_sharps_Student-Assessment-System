using System;
using System.Collections.Generic;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.Models.Academic;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class TopicManagementForm : PageForm
    {
        private readonly ComboBox subjectCombo = UiFactory.Combo();
        private readonly DataGridView grid = UiFactory.Grid(new[] { "Topic / Competency", "Description", "Question Count" });
        private readonly TextBox nameBox = UiFactory.TextBox();
        private readonly TextBox descriptionBox = UiFactory.TextBox(string.Empty, 260, true);
        private readonly Label editorTitle = UiFactory.Label("Add Topic", true);
        private List<TopicRecord> records = new List<TopicRecord>();
        private int editingId;

        public TopicManagementForm()
        {
            SetHeader("Subject Topics & Competencies", "Maintain the topic catalog used to classify assessment questions.", subjectCombo);
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionChanged += delegate { LoadSelectedIntoEditor(); };

            Control left = UiFactory.Stack(
                UiFactory.Row(
                    UiFactory.Button("Add", ButtonKind.Primary, delegate { BeginAdd(); }),
                    UiFactory.Button("Edit", ButtonKind.Secondary, delegate { LoadSelectedIntoEditor(); }),
                    UiFactory.Button("Delete", ButtonKind.Danger, delegate { DeleteSelected(); })),
                grid);
            Control right = UiFactory.Stack(
                editorTitle,
                UiFactory.Field("Topic name", nameBox),
                UiFactory.Field("Description", descriptionBox),
                UiFactory.Row(
                    UiFactory.Button("Cancel", ButtonKind.Secondary, delegate { BeginAdd(); }),
                    UiFactory.Button("Save", ButtonKind.Primary, delegate { SaveTopic(); })));
            AddBody(UiFactory.TwoColumns(UiFactory.Card("Topics", left), UiFactory.Card("Topic Editor", right), 66F, 430));

            subjectCombo.SelectedIndexChanged += delegate { LoadTopics(); };
            Load += delegate { LoadSubjects(); };
        }

        private void LoadSubjects()
        {
            try
            {
                subjectCombo.Items.Clear();
                foreach (LookupItem subject in AppServices.Tests.GetSubjects()) subjectCombo.Items.Add(subject);
                if (subjectCombo.Items.Count > 0) subjectCombo.SelectedIndex = 0;
                else LoadTopics();
            }
            catch (Exception ex) { ShowError("Unable to load subjects.\n\n" + ex.Message); }
        }

        private void LoadTopics()
        {
            try
            {
                LookupItem subject = subjectCombo.SelectedItem as LookupItem;
                records = subject == null ? new List<TopicRecord>() : AppServices.Questions.GetTopics(subject.Id);
                grid.Rows.Clear();
                foreach (TopicRecord topic in records)
                {
                    int row = grid.Rows.Add(topic.Name, topic.Description, topic.QuestionCount);
                    grid.Rows[row].Tag = topic;
                }
                BeginAdd();
            }
            catch (Exception ex) { ShowError("Unable to load topics.\n\n" + ex.Message); }
        }

        private void BeginAdd()
        {
            editingId = 0;
            editorTitle.Text = "Add Topic";
            nameBox.Clear();
            descriptionBox.Clear();
        }

        private TopicRecord SelectedTopic()
        {
            return grid.CurrentRow == null ? null : grid.CurrentRow.Tag as TopicRecord;
        }

        private void LoadSelectedIntoEditor()
        {
            TopicRecord topic = SelectedTopic();
            if (topic == null) return;
            editingId = topic.TopicId;
            editorTitle.Text = "Edit Topic";
            nameBox.Text = topic.Name;
            descriptionBox.Text = topic.Description;
        }

        private void SaveTopic()
        {
            LookupItem subject = subjectCombo.SelectedItem as LookupItem;
            try
            {
                AppServices.Questions.SaveTopic(new TopicRecord
                {
                    TopicId = editingId,
                    SubjectId = subject == null ? 0 : subject.Id,
                    Name = nameBox.Text.Trim(),
                    Description = descriptionBox.Text.Trim()
                });
                LoadTopics();
                ShowInfo("Topic saved successfully.");
            }
            catch (Exception ex) { ShowError("Unable to save the topic.\n\n" + ex.Message); }
        }

        private void DeleteSelected()
        {
            TopicRecord topic = SelectedTopic();
            if (topic == null) { ShowError("Select a topic first."); return; }
            if (!Confirm("Delete the topic '" + topic.Name + "'?")) return;
            try
            {
                AppServices.Questions.DeleteTopic(topic.TopicId);
                LoadTopics();
                ShowInfo("Topic deleted successfully.");
            }
            catch (Exception ex) { ShowError("Unable to delete the topic.\n\n" + ex.Message); }
        }
    }
}
