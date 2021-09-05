using CustomerWebService.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Security.Claims;
using System.Web.Http;
using UserWebService.Models;

namespace UserWebService.Controllers
{
    public class ContactController : ApiController
    {
        //Example: http://localhost:4095/api/contact/get
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwContact> Get()
        {
            var identity = (ClaimsIdentity)User.Identity;
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var a = entities.vwContacts.ToList();
                return a;
            }
        }

        // GET: Contact
        //Example: http://localhost:4095/api/contact/getbycustomerid/1
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwContact> GetByCustomerId(long id)
        {
            //var identity = (ClaimsIdentity)User.Identity;
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                IEnumerable<vwContact> a = entities.vwContacts.Where(e => e.CustomerId == id).ToList();
                return a;
            }
        }

        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpPost]
        ///http://localhost:4095/api/contact/InsertContact
        public string InsertContact(List<ContactViewModel> Contact)
        {
            //if (!ModelState.IsValid)
            //{
            //    return "Error in input data";
            //}

            string outputs = "";
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                try
                {
                    var entity = new Contact();
                    entity.CustomerId = Contact.First().CustomerId;
                    entity.ContactTypeId = Contact.First().ContactTypeId;
                    entity.Address = Contact.First().Address;
                    entity.Phone = Contact.First().Phone;
                    entity.WebSite = Contact.First().WebSite;
                    entity.Email = Contact.First().Email;
                    entity.Represent = Contact.First().Represent;
                    entity.RepMobileNo = Contact.First().RepMobileNo;
                    entity.PostCode = Contact.First().PostCode;

                    entities.Contacts.Add(entity);
                    entities.SaveChanges();
                    //Contact.First().ContactId = entity.ContactId; //Very very very important, if this is not, each save changes will create new recored again again and again, even update a record will update it and hit save changes button after it will create a new record, This events will occur even there is no contro on duplication.
                    outputs = "Inserted";
                }
                catch (DbEntityValidationException ex)
                {
                    if (ex.InnerException.InnerException.Message.Contains("duplicate key"))
                        outputs = "duplicate";
                    else
                        outputs = ex.InnerException.InnerException.Message;
                }                
            }            
            return outputs;
        }

        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpPost]
        public string UpdateContact(List<ContactViewModel> Contact)
        {
            //if (!ModelState.IsValid)
            //{
            //    return "Error in input data";
            //}            

            string outputs = "";            
            var nif = Contact.First().ContactId;
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                try
                {
                    var a = entities.Contacts.FirstOrDefault(f => f.ContactId == nif);
                    if (a != null)
                    {
                        a.Address = Contact.First().Address;
                        a.ContactTypeId = Contact.First().ContactTypeId;
                        a.Phone = Contact.First().Phone;
                        a.Email = Contact.First().Email;
                        a.WebSite = Contact.First().WebSite;
                        a.Represent = Contact.First().Represent;
                        a.RepMobileNo = Contact.First().RepMobileNo;
                        a.PostCode = Contact.First().PostCode;                        
                        entities.SaveChanges();                        
                        outputs = "Updated";
                    }
                }
                catch (Exception ex)
                {
                    if (ex.InnerException.InnerException != null)
                        if (ex.InnerException.InnerException.Message.Contains("duplicate key"))
                            outputs = "duplicate";
                        else
                            outputs = ex.Message;
                }
            }            
            return outputs;
        }

        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpPost]
        public string DestroyContact(List<ContactViewModel> Contact)
        {
            if (!ModelState.IsValid)
            {
                return "Error in input data";
            }

            string outputs = "";
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                try
                {
                    var entity = new Contact();

                    entity.ContactId = Convert.ToInt32(Contact.First().ContactId);

                    entities.Contacts.Attach(entity);
                    entities.Contacts.Remove(entity);
                    entities.SaveChanges();
                    outputs = "Deleted";
                }
                catch (Exception ex)
                {
                    outputs = ex.InnerException.InnerException.Message;
                }
            }
            return outputs;
        }
    }
}