using HotelProject.BusinessLayer.Abstract;
using HotelProject.DataAccessLayer.Abstract;
using HotelProject.DataAccessLayer.EntityFramework;
using HotelProject.EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelProject.BusinessLayer.Concrete
{
    public class SendMessageManager : ISendMessageService
    {
        private readonly ISendMessageDal _sendmessageDal;

        public SendMessageManager(ISendMessageDal messageDal)
        {
            _sendmessageDal = messageDal;
        }

        public void TDelete(SendMessage t)
        {
            _sendmessageDal.Delete(t);
        }

        public SendMessage TGetByID(int id)
        {
           return _sendmessageDal.GetByID(id);
        }

        public int TGetSendMessageCount()
        {
            return _sendmessageDal.GetSendMessageCount();
        }

        public List<SendMessage> TGetList()
        {
            return _sendmessageDal.GetList();
        }

        public void TInsert(SendMessage t)
        {
            _sendmessageDal.Insert(t);
        }

        public void TUpdate(SendMessage t)
        {
            _sendmessageDal.Update(t);
        }
    }
}
