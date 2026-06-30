using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace JobesApi.Common1
{
    public class Converter
    {
        public static TTarget ConvertByAutoMapper<TSource, TTarget>(TSource users   )
        {
            //AutoMapper.MapperConfiguration Hagdara = new AutoMapper.MapperConfiguration(configMethod);
            // הגדרת אופני המיפוי
            
            MapperConfiguration Hagdara = new MapperConfiguration
                (
                a => a.CreateMap<TSource, TTarget>().ReverseMap()
                );

            Mapper mapper = new Mapper(Hagdara);
            TTarget obj = mapper.Map<TTarget>(users);

            return obj;
        }
       
        public static List<TTarget> ConvertList<TSource, TTarget>(List<TSource> listsource)
        {
            List<TTarget> listTarget = new List<TTarget>();
            foreach (TSource source in listsource)
            {
                listTarget.Add(ConvertByAutoMapper<TSource, TTarget>(source));
            }
            return listTarget;

        }
    }
}