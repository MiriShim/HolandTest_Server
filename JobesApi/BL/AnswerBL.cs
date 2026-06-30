using DTO;
using JobesApi.Common1;
using JobesApi.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace JobesApi.BL
{
    public class AnswerBL
    {
        public void AddNewAnswer(AnswerDTO answer)
        {
            using (SimiEntities ctx = new SimiEntities())
            {
                Answer AnswerEntity = Converter.ConvertByAutoMapper<AnswerDTO, Answer>(answer);
                ctx.Answers.Add(AnswerEntity);
                ctx.SaveChanges();
            }
                

           
        }
    }
}