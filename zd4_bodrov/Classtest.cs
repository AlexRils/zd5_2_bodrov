using System;
using System.Collections.Generic;
using System.Text;

namespace zd4_bodrov
{
   public class Classtest
    {

        public string CheckLogin(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return "заполните поля";
            }
            return "ОК";
        }

        public string CheckCredit(string sumText, string sroktext, int pickerindex)
        {
            if (!double.TryParse(sumText, out double sumcredit))
            {
                return "Введите сумму кредита";
            }

            if (!int.TryParse(sroktext, out int months))
            {
                return "Введите срок кредита";
            }

            if (sumcredit >= 30000000)
            {
                return "Не много тебе?";
            }

            if (months >= 360)
            {
                return "Слишком долий срок";
            }

            if (pickerindex == -1)
            {
                return "Введите тип ";
            }

            return "ОК";
        }



    }
}
