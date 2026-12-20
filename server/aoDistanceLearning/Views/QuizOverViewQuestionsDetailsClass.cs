using Contensive.Addons.DistanceLearning.Controllers;
using Contensive.Addons.DistanceLearning.Models;
using Contensive.BaseClasses;
using Contensive.Models.Db;
using System;
using System.Collections.Generic;

namespace Contensive.Addons.DistanceLearning {
    /// <summary>
    /// addon
    /// </summary>
    public class QuizOverViewQuestionsDetailsClass : AddonBaseClass {
        public override object Execute(CPBaseClass cp) {
            if (!cp.User.IsAdmin) {
                return "<p>Administrator access required.</p>";
            }
            string result = "";
            try {

                string qs;
                CPCSBaseClass cs = cp.CSNew();
                QuizQuestionModel question = DbBaseModel.create<QuizQuestionModel>(cp, cp.Doc.GetInteger(Constants.rnQuestionId));
                QuizModel quiz = null;
                if (question == null) {
                    int quizId = cp.Doc.GetInteger(Constants.rnQuizId);
                    quiz = DbBaseModel.create<QuizModel>(cp, quizId);
                    if (quiz == null) {
                        qs = cp.Doc.RefreshQueryString;
                        qs = cp.Utils.ModifyQueryString(qs, "dstFeatureGuid", Constants.portalFeatureDashboard);
                        cp.Response.Redirect("?" + qs, "no quiz found");
                        return result;
                    } else {
                        question = new QuizQuestionModel();
                        question.quizId = quiz.id;
                    }
                }
                if (quiz == null) {
                    quiz = DbBaseModel.create<QuizModel>(cp, question.quizId);
                }
                string button = cp.Doc.GetTextUnsafe("button");
                if (!string.IsNullOrEmpty(button)) { cp.Html.VerifyFormCsrf(); }
                switch (button) {
                    case Constants.buttonSave:
                        question.copy = cp.Doc.GetTextSafe("copy");
                        question.points = cp.Doc.GetInteger("points");
                        question.instructions = cp.Doc.GetTextUnsafe("instructions");
                        question.quizId = cp.Doc.GetInteger("quizId");
                        question.subjectID = cp.Doc.GetInteger("SubjectId");
                        question.sortOrder = cp.Doc.GetTextUnsafe("SortOrder");
                        question.save(cp);
                        List<QuizAnswerModel> quizAnswersList = QuizAnswerModel.getAnswersForQuestionList(cp, question.id);
                        foreach (QuizAnswerModel quizAnswer in quizAnswersList) {
                            quizAnswer.copy = cp.Doc.GetTextSafe(Constants.rnAnswerCopy + quizAnswer.id);
                            quizAnswer.correct = cp.Doc.GetBoolean("Correct" + quizAnswer.id);
                            quizAnswer.save(cp);
                            qs = cp.Doc.RefreshQueryString;
                            qs = cp.Utils.ModifyQueryString(qs, Constants.rnQuizId, question.quizId.ToString());
                            qs = cp.Utils.ModifyQueryString(qs, "dstFeatureGuid", Constants.portalFeatureQuizOverviewQuestionList);
                            cp.Response.Redirect("?" + qs, "saved question");
                        }

                        for (int ptr = 0; ptr <= Constants.maxQuestionAnswer - 1; ptr++) {
                            string answerCopy = cp.Doc.GetTextSafe(Constants.rnAnswerCopyBlank + ptr.ToString());
                            if (!string.IsNullOrEmpty(answerCopy)) {
                                QuizAnswerModel newAnswer = new QuizAnswerModel();
                                newAnswer.copy = answerCopy;
                                newAnswer.correct = cp.Doc.GetBoolean(Constants.rnCorrectBlank + ptr.ToString());
                                newAnswer.questionID = question.id;
                                newAnswer.save(cp);
                            }
                        }
                        qs = cp.Doc.RefreshQueryString;
                        qs = cp.Utils.ModifyQueryString(qs, Constants.rnQuizId, question.quizId.ToString());
                        qs = cp.Utils.ModifyQueryString(qs, "dstFeatureGuid", Constants.portalFeatureQuizOverviewQuestionList);
                        cp.Response.Redirect("?" + qs, "saved question");
                        break;
                    case Constants.buttonCancel:
                        qs = cp.Doc.RefreshQueryString;
                        qs = cp.Utils.ModifyQueryString(qs, Constants.rnQuizId, question.quizId.ToString());
                        qs = cp.Utils.ModifyQueryString(qs, "dstFeatureGuid", Constants.portalFeatureQuizOverviewQuestionList);
                        cp.Response.Redirect("?" + qs, "cancel question details");
                        break;
                }

                //
                BaseClasses.LayoutBuilder.LayoutBuilderNameValueBaseClass layout = cp.AdminUI.CreateLayoutBuilderNameValue();
                layout.isOuterContainer = true;
                layout.addFormHidden("questionId", question.id.ToString());
                layout.addFormHidden(Constants.rnQuizId, question.quizId.ToString());
                //questionForm.body = innerBody;
                layout.addFormButton(Constants.buttonSave);
                layout.addFormButton(Constants.buttonCancel);
                layout.isOuterContainer = true;
                //questionForm.addRow();
                if (question.id == 0) {
                    layout.title = "<b>New Question</b></br>";
                } else {
                    layout.title = "<b>Question " + question.id + "  </b></br>";
                }
                layout.addRow();
                layout.rowName = "Question </b>";
                layout.rowValue = cp.Html.InputText(Constants.rnQuestionCopy, question.copy, 255, "qtext", "js-qText");
                layout.rowHelp = "The question as it appears on the quiz.";
                //questionForm.addRow();
                //questionForm.rowName = "Points* </b>";
                //questionForm.rowValue = cp.Html.InputText("points", question.points.ToString());
                //
                //
                List<QuizAnswerModel> quizAnswerList = QuizAnswerModel.getAnswersForQuestionList(cp, question.id);
                int descnt = 0;
                int cnt = Constants.maxQuestionAnswer;
                foreach (QuizAnswerModel quizAnswer in quizAnswerList) {
                    descnt++;
                    layout.addRow();
                    layout.rowName = "Answer " + descnt;
                    layout.rowValue = cp.Html.InputText(Constants.rnAnswerCopy + quizAnswer.id, quizAnswer.copy, 255, "answerOneClass", "js-answerOne")
                        + "<br>" + cp.Html.CheckBox("Correct" + quizAnswer.id, quizAnswer.correct) + " Correct Answer";
                    cnt--;

                }

                if (cnt > 0) {
                    for (int ptr = 0; ptr < cnt; ptr++) {
                        descnt++;
                        layout.addRow();
                        layout.rowName = "Answer " + descnt;
                        layout.rowValue = cp.Html.InputText(Constants.rnAnswerCopyBlank + ptr, "", 255, "answerOneClass", "js-answerOne")
                            + "<br>" + cp.Html.CheckBox(Constants.rnCorrectBlank + ptr, false) + " Correct Answer";
                    }
                }
                layout.rowHelp = "";
                layout.addRow();
                layout.rowName = "Subject</b>";
                layout.rowValue = cp.Html.SelectContent(Constants.rnSubjectId, question.subjectID.ToString(), Constants.cnQuizSubjects, "(quizid=" + quiz.id.ToString() + ")", "Select Subject");
                layout.rowHelp = "Add a subject for this question. to add subjects, use the quiz details form.";
                layout.addRow();
                layout.rowName = "Sort Order </b>";
                layout.rowValue = cp.Html.InputText("SortOrder", question.sortOrder.ToString());
                layout.rowHelp = "Use this alphanumeric text field to order your questions. ";
                layout.addRow();
                layout.rowName = "Answer Information</b>";
                layout.rowValue = cp.Html.InputWysiwyg("instructions", question.instructions, CPHtmlBaseClass.EditorUserScope.CurrentUser, CPHtmlBaseClass.EditorContentScope.Page);
                layout.rowHelp = "<p>This is a list of instructions that go on the Start page. You can describe the quiz, its purpose, how you take it, etc. </p>";
                //
                result = GenericController.getTabWrapper(cp, layout.getHtml(), "Questions", quiz);

                // Note: layout.styleSheet deprecated - styles now handled by layout builder
                List<QuizQuestionModel> questionList = QuizQuestionModel.getQuestionsForQuizList(cp, question.id);
                //
                // 
                foreach (QuizQuestionModel questions in questionList) {
                    //
                    //this next statement is like a cs.open but opens the object to get there field
                }
            } catch (Exception ex) {
                cp.Site.ErrorReport(ex, "execute");
            }
            return result;


        }
        //
        // ===============================================================================
        // handle errors for this class
        // ===============================================================================
        //
        private void errorReport(CPBaseClass cp, Exception ex, string method) {
            cp.Site.ErrorReport(ex, "error in addonTemplateCs2005.blankClass.getForm");
        }
    }
}
