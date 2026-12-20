
using Contensive.Addons.DistanceLearning.Controllers;
using Contensive.Addons.DistanceLearning.Models;
using Contensive.BaseClasses;
using Contensive.Models.Db;
using System;

namespace Contensive.Addons.DistanceLearning {
    public class QuizOverviewResponseDetailsClass : AddonBaseClass {
        public override object Execute(CPBaseClass cp) {
            if (!cp.User.IsAdmin) {
                return "<p>Administrator access required.</p>";
            }
            string result = "";
            try {
                int responseId = cp.Doc.GetInteger(Constants.rnResponseId);
                QuizResponseModel response = DbBaseModel.create<QuizResponseModel>(cp, responseId);
                QuizModel quiz = DbBaseModel.create<QuizModel>(cp, response.quizID);
                var member = DbBaseModel.create<PersonModel>(cp, response.memberID);
                if (member == null) {
                    member = DbBaseModel.addDefault<PersonModel>(cp, response.memberID);
                    member.name = "unknown";
                }
                string button = cp.Doc.GetTextUnsafe(Constants.rnButton);
                if (!string.IsNullOrEmpty(button)) { cp.Html.VerifyFormCsrf(); }
                if (button == Constants.buttonCancel) {
                    // -- go back to response
                    string qs = cp.Doc.RefreshQueryString;
                    qs = cp.Utils.ModifyQueryString(qs, "dstFeatureGuid", Constants.portalFeatureQuizOverviewResults, true);
                    qs = cp.Utils.ModifyQueryString(qs, Constants.rnQuizId, quiz.id.ToString(), true);
                    cp.Response.Redirect("?" + qs, "cancel response details");
                    return "";
                }
                BaseClasses.LayoutBuilder.LayoutBuilderBaseClass form = cp.AdminUI.CreateLayoutBuilder();
                form.title = "Quiz Response";
                form.description = ""
                    + cp.Html.div("Date Completed: " + response.dateSubmitted.ToShortDateString())
                    + cp.Html.div("Participant: " + member.name)
                    + "";
                cp.Doc.SetProperty("id", responseId.ToString());
                form.body = cp.Html.div(cp.Addon.Execute(Constants.scoreCardAddon), "", "onlineQuiz"); ;
                form.addFormButton(Constants.buttonCancel);
                form.addFormHidden(Constants.rnQuizId, quiz.id.ToString());
                form.addFormHidden(Constants.rnResponseId, response.id.ToString());
                result = form.getHtml();
                result = GenericController.getTabWrapper(cp, result, "Results", quiz);
            } catch (Exception ex) {
                cp.Site.ErrorReport(ex, "execute");
            }
            return result;


        }
    }
}