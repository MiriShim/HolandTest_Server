using DTO;
using JobesApi.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace JobesApi.BL
{
    public class QuestionBL
    {
        public List<QuestionDTO> GetAllQuestion()
        {
            SimiEntities ctx = new SimiEntities();
            List<Question> ListOFQuestions = ctx.Questions.ToList();

            var r = Common1.Converter.ConvertList<Question, QuestionDTO>(ListOFQuestions);

            return r;
        }
        
    }
}