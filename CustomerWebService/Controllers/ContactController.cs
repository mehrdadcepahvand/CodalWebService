using CustomerWebService.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Globalization;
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
        public IEnumerable<vwContact> GetByCustomerId(string id)
        {
            var cus_id = "";
            var req_id = "";

            if (id.Contains('_'))
            {
                cus_id = id.Split('_')[0];
                req_id = id.Split('_')[1];
            }
            else
                cus_id = id;
            Int64 cusId = Convert.ToInt64(cus_id);
            Int32 reqId = 0;
            if (!string.IsNullOrEmpty(req_id) & req_id != "null")
                reqId = Convert.ToInt32(req_id);
            List<vwContact> a = new List<vwContact>();
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                if (reqId != 0)
                    a = entities.vwContacts.Where(e => e.RequestId == reqId).ToList();
                else
                    a = entities.vwContacts.Where(e => e.CustomerId == cusId).ToList();                
                return a;
            }
        }

        //Example: http://localhost:4095/api/contact/GetContactByRequest
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwContact> GetContactByRequest(string Id)
        {
            Int64 reqId = Convert.ToInt32(Id);
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var a = entities.vwContacts.Where(x => x.RequestId == reqId).ToList();
                return a;
            }
        }

        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpPost]
        ///http://localhost:4095/api/contact/CreateShareHolder
        public string CreateShareHolder(List<Shareholder> Share)
        {            
            string outputs = "";

            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                int? RequestId = Share[0].RequestId;
                string NationalCode = Share[0].NationalCode;
                if (entities.Shareholders.FirstOrDefault(x => x.RequestId == RequestId & x.NationalCode == NationalCode) != null)
                    outputs += "duplicate ";
                else
                    try
                    {
                        var entity = new Shareholder();
                        entity.RealLegalId = Share[0].RealLegalId;
                        entity.LegalTypeId = Share[0].LegalTypeId;                        
                        entity.RequestId = Share[0].RequestId;
                        entity.CustomerId = Share[0].CustomerId;
                        entity.Name = Share[0].Name;
                        entity.LastName = Share[0].LastName;
                        entity.NationalCode = Share[0].NationalCode;
                        entity.StockPercent = Share[0].StockPercent;
                        entity.EconomicSectorTypeId = Share[0].EconomicSectorTypeId;
                        entities.Shareholders.Add(entity);
                        entities.SaveChanges();
                        outputs += "Inserted_";
                    }
                    catch (DbEntityValidationException ex)
                    {
                        if (ex.InnerException.InnerException.Message.Contains("duplicate key"))
                            outputs += "duplicate _";
                        else
                            outputs += ex.InnerException.InnerException.Message + "_";
                    }
            }
            return outputs;
        }

        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpPost]
        ///http://localhost:4095/api/contact/CreateShareHolderRange
        public string CreateShareHolderRange(List<Shareholder> Share)
        {
            string outputs = "";

            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                try
                {                    
                    entities.Shareholders.AddRange(Share);
                    entities.SaveChanges();
                    outputs += "Inserted";
                }
                catch (DbEntityValidationException ex)
                {
                    if (ex.InnerException.InnerException.Message.Contains("duplicate key"))
                        outputs += "duplicate ";
                    else
                        outputs += ex.InnerException.InnerException.Message + "_";
                }
            }
            return outputs;
        }

        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpPost]
        ///http://localhost:4095/api/contact/UpdateShareHolder
        public string UpdateShareHolder(List<Shareholder> Share)
        {
            string outputs = "";            
            var id = Share[0].Id;
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                try
                {
                    var a = entities.Shareholders.FirstOrDefault(f => f.Id == id);
                    if (a != null)
                    {
                        a.RealLegalId = Share[0].RealLegalId;
                        a.LegalTypeId = Share[0].LegalTypeId;
                        a.EconomicSectorTypeId = Share[0].EconomicSectorTypeId;
                        a.RequestId = Share[0].RequestId;
                        a.CustomerId = Share[0].CustomerId;
                        a.Name = Share[0].Name;
                        a.LastName = Share[0].LastName;
                        a.NationalCode = Share[0].NationalCode;
                        a.StockPercent = Share[0].StockPercent;

                        ///Reset Scores because the above parameters are changed
                        a.OwnerQualificationScore = null;                        
                        a.StrategicImportanceScore = null;                        
                        a.EconomicSectorScore = null;
                        a.GoverningLawsScore = null;
                        a.LegalTypeScore = null;
                        a.WeightedAverage = null;
                        entities.SaveChanges();
                        outputs += "Updated";
                    }
                }
                catch (DbEntityValidationException ex)
                {
                    if (ex.InnerException.InnerException.Message.Contains("duplicate key"))
                        outputs += "duplicate ";
                    else
                        outputs += ex.InnerException.InnerException.Message;
                }
            }         
            return outputs;
        }

        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpPost]
        ///http://localhost:4095/api/contact/UpdateShareHolderScore
        public string UpdateShareHolderScore(List<Shareholder> Share)
        {
            string outputs = "";
            var id = Share[0].Id;
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                try
                {
                    var a = entities.Shareholders.FirstOrDefault(f => f.Id == id);
                    if (a != null)
                    {                        
                        ///Scores
                        if (Share[0].OwnerQualificationScore != null)
                            a.OwnerQualificationScore = Share[0].OwnerQualificationScore;
                        if (Share[0].StrategicImportanceScore != null)
                            a.StrategicImportanceScore = Share[0].StrategicImportanceScore;
                        if (Share[0].EconomicSectorScore != null)
                            a.EconomicSectorScore = Share[0].EconomicSectorScore;
                        if (Share[0].GoverningLawsScore != null)
                            a.GoverningLawsScore = Share[0].GoverningLawsScore;
                        if (Share[0].LegalTypeScore != null)
                            a.LegalTypeScore = Share[0].LegalTypeScore;
                        if (Share[0].WeightedAverage != null)
                            a.WeightedAverage = Share[0].WeightedAverage;
                        if (Share[0].SurveyBy != null)
                            a.SurveyBy = Share[0].SurveyBy;
                        a.SurveyDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));

                        entities.SaveChanges();
                        outputs += "Updated";
                    }
                }
                catch (DbEntityValidationException ex)
                {
                    if (ex.InnerException.InnerException.Message.Contains("duplicate key"))
                        outputs += "duplicate ";
                    else
                        outputs += ex.InnerException.InnerException.Message;
                }
            }
            return outputs;
        }

        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpPost]
        ///http://localhost:4095/api/contact/CreateSignOwner
        public string CreateSignOwner(List<SignatureOwner> Sign)
        {
            string outputs = "";

			foreach (var item in Sign)
                using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
                {
                    try
                    {
                        var entity = new SignatureOwner();
                        entity.RequestId = item.RequestId;
                        entity.CustomerId = item.CustomerId;
                        entity.Name = item.Name;
                        entity.LastName = item.LastName;
                        entity.NationalCode = item.NationalCode;
                        entity.CellPhone = item.CellPhone;
                        entity.Position = item.Position;
                        entity.OfficialNewsDate = (item.OfficialNewsDate != null) ? ((!item.OfficialNewsDate.Contains("/")) ? new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(Convert.ToDouble(item.OfficialNewsDate)).ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR")) : item.OfficialNewsDate) : null;
                        entity.OfficialNewsNo = item.OfficialNewsNo;
                        entity.Gender = item.Gender;

                        entities.SignatureOwners.Add(entity);
                        entities.SaveChanges();                        
                        outputs += "Inserted_";
                    }
                    catch (DbEntityValidationException ex)
                    {
                        if (ex.InnerException.InnerException.Message.Contains("duplicate key"))
                            outputs += "duplicate _";
                        else
                            outputs += ex.InnerException.InnerException.Message + "_";
                    }
                }
            return outputs;
        }

		[AllowAnonymous]
		[Authorize(Roles = "Admin, Normal")]
		[HttpPost]
		public string UpdateSignOwner(List<SignatureOwner> Sign)
		{
			//if (!ModelState.IsValid)
			//{
			//    return "Error in input data";
			//}            

			string outputs = "";
			var nif = Sign.First().Id;
			using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
			{
				try
				{
					var entity = entities.SignatureOwners.FirstOrDefault(f => f.Id == nif);
					if (entity != null)
					{
						entity.Name = Sign.First().Name;
						entity.LastName = Sign.First().LastName;
						entity.NationalCode = Sign.First().NationalCode;
						entity.CellPhone = Sign.First().CellPhone;
						entity.Position = Sign.First().Position;
						entity.OfficialNewsDate = (Sign.First().OfficialNewsDate != null) ? ((!Sign.First().OfficialNewsDate.Contains("/")) ? new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(Convert.ToDouble(Sign.First().OfficialNewsDate)).ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR")) : Sign.First().OfficialNewsDate) : null;
						entity.OfficialNewsNo = Sign.First().OfficialNewsNo;
						entity.Gender = Sign.First().Gender;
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
		public string DestroySignOwner(List<SignatureOwner> Sign)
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
					var entity = new SignatureOwner();

					entity.Id = Convert.ToInt32(Sign.First().Id);

					entities.SignatureOwners.Attach(entity);
					entities.SignatureOwners.Remove(entity);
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
                    entity.RequestId = Contact.First().RequestId;
                    entity.CustomerId = Contact.First().CustomerId;
                    entity.ContactTypeId = Contact.First().ContactTypeId;
                    entity.Address = Contact.First().Address;
                    entity.Phone = Contact.First().Phone;
                    entity.WebSite = Contact.First().WebSite;
                    entity.Email = Contact.First().Email;
                    entity.Represent = Contact.First().Represent;
                    entity.RepMobileNo = Contact.First().RepMobileNo;
                    entity.RepPhone = Contact.First().RepPhone;
                    entity.PostCode = Contact.First().PostCode;
                    entity.Province = Contact.First().Province;
                    entity.City = Contact.First().City;
                    entity.CusNatCode = Contact.First().CusNatCode;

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
                        a.Province = Contact.First().Province;
                        a.City = Contact.First().City;
                        a.Address = Contact.First().Address;
                        a.ContactTypeId = Contact.First().ContactTypeId;
                        a.Phone = Contact.First().Phone;
                        a.Email = Contact.First().Email;
                        a.WebSite = Contact.First().WebSite;
                        a.Represent = Contact.First().Represent;
                        a.RepMobileNo = Contact.First().RepMobileNo;
                        a.PostCode = Contact.First().PostCode;
                        a.RepPhone = Contact.First().RepPhone;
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

        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpPost]
        public string DestroyShare(List<vwShareholder> Contact)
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
                    var entity = new Shareholder
                    {
                        Id = Contact.First().Id
                    };
                    entities.Shareholders.Attach(entity);
                    entities.Shareholders.Remove(entity);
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