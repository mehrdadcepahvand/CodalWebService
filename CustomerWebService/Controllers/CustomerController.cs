using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Security.Claims;
using System.Web.Http;
using System.Data.Entity.Validation;
using UserWebService.Models;
using CustomerWebService.Models.Customer;
using System.Globalization;

namespace CustomerWebService.Controllers
{
    public class CustomerController : ApiController
    {
        //Example: http://localhost:4095/api/customer/get
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwCustomer> Get()
        {
            var identity = (ClaimsIdentity)User.Identity;
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var a = entities.vwCustomers.ToList().OrderBy(o => o.Name);
                return a;
            }
        }

        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwCustomer> GetToBeFeased()
        {
            var identity = (ClaimsIdentity)User.Identity;
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                /////Not send to ceo by rankManager or returned by ceo to rankingManager (code 3)
                var a = entities.vwCustomers.Where(x=>string.IsNullOrEmpty(x.RankManagerReportToCeoDate) | x.CEOFeasStatusTypeId==3 | x.CEOFeasStatusTypeId==0 | x.CEOFeasStatusTypeId==null).ToList().OrderBy(o => o.Name);
                return a;
            }
        }

        //Example: http://localhost:4095/api/customer/getDrpCusCont
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwDrpCusForContact> GetDrpCusCont()
        {
            var identity = (ClaimsIdentity)User.Identity;
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var a = entities.vwDrpCusForContacts.ToList().OrderBy(o => o.Name);
                return a;
            }
        }

        //Example: http://localhost:4095/api/customer/getDrpCusContract
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwDrpCusForContract> GetDrpCusContract()
        {
            var identity = (ClaimsIdentity)User.Identity;
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var a = entities.vwDrpCusForContracts.ToList().OrderBy(o => o.Name);
                return a;
            }
        }

        //Example: http://localhost:4095/api/customer/GetContCus
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwContactCu> GetContCus()
        {
            var identity = (ClaimsIdentity)User.Identity;
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var a = entities.vwContactCus.ToList();
                return a;
            }
        }

        //Example: http://localhost:4095/api/customer/GetContractCus
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwContractCu> GetContractCus()
        {
            var identity = (ClaimsIdentity)User.Identity;
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var a = entities.vwContractCus.ToList();
                return a;
            }
        }

        //Example: http://localhost:4095/api/customer/GetByName/abc
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<Customer> GetBySiteNo(string id)
        {
            var identity = (ClaimsIdentity)User.Identity;
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                IEnumerable<Customer> a = entities.Customers.Where(e => e.Name == id).ToList();
                return entities.Customers.Where(e=>e.Name == id).ToList();
            }
        }

        //Example: http://localhost:4095/api/customer/get/1,11,,,        
        //[Authorize(Roles = "Admin, Normal")]
        //[HttpGet]
        //public List<Customer> Get(string id)
        //{
        //    var identity = (ClaimsIdentity)User.Identity;

        //    //s pattern { s: SiteId + "," + EquipmentNo + "," + EquipmentName + "," + Man + "," + Model };
        //    string s = id.Replace('$', '.');
        //    using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
        //    {
        //        try
        //        {
        //            var SiteId = Convert.ToInt32(s.Split(',')[0]);
        //            Int64 EquipmentNo = 0;
        //            if (s.Split(',')[1] != "")
        //                EquipmentNo = Convert.ToInt64(s.Split(',')[1]);
        //            var EquipmentName = s.Split(',')[2];
        //            var Man = s.Split(',')[3];
        //            var Model = s.Split(',')[4];
        //            List<Customer> eq = entities.Customers.ToList();
        //            //if (s.Split(',')[0] != "" & s.Split(',')[0] != "0")
        //            //    eq = eq.Where(x => x.SiteNo == SiteId).ToList();
        //            //if (s.Split(',')[1] != "")
        //            //    eq = eq.Where(x => x.EquipmentNo == EquipmentNo).ToList();
        //            //if (EquipmentName != "")
        //            //    eq = eq.Where(x => x.EquipmentName.IndexOf(EquipmentName, StringComparison.InvariantCultureIgnoreCase) != -1).ToList(); // implementing LIKE and ignoring case sensetivity
        //            //if (Man != "")
        //            //{
        //            //    eq = eq.Where(x => x.Manufacturer != null).ToList();
        //            //    eq = eq.Where(x => x.Manufacturer.IndexOf(Man, StringComparison.InvariantCultureIgnoreCase) != -1).ToList();
        //            //}
        //            //if (Model != "")
        //            //{
        //            //    eq = eq.Where(x => x.ModelNo != null).ToList();
        //            //    eq = eq.Where(x => x.ModelNo.IndexOf(Model, StringComparison.InvariantCultureIgnoreCase) != -1).ToList();
        //            //}
        //            return eq;
        //        }
        //        catch (Exception ex)
        //        {
        //            return null;
        //        }
        //    }
        //}


        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpPost]
        ///http://localhost:4095/api/customer/InsertCustomer
        public string InsertCustomer(List<CustomerViewModel> Custom)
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
                    var entity = new Customer();
                    entity.CustomerId = Convert.ToInt32(Custom.First().CustomerId);                    
                    entity.Name = Custom.First().Name;
                    entity.LastName = Custom.First().LastName;
                    entity.RegNumber = Custom.First().RegNumber;
                    entity.EconomicCode = Custom.First().EconomicCode;
                    if (Custom.First().CustomerTypeId == 0)
                        entity.CustomerTypeId = 1;
                    else
                        entity.CustomerTypeId = Custom.First().CustomerTypeId;
                    entity.RealLegalId = Custom.First().RealLegalId;
                    entity.RegLocation = Custom.First().RegLocation;
                    entity.StabDate = Custom.First().StabDate;
                    entity.StaffNo = Custom.First().StaffNo;
                    entity.CEOName = Custom.First().CEOName;
                    entity.MainActDescr = Custom.First().MainActDescr;
                    entity.IndustryAct = Custom.First().IndustryAct;                    
                    entity.CreationDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));

                    entities.Customers.Add(entity);
                    entities.SaveChanges();
                    Custom.First().CustomerId = (int)entity.CustomerId; //Very very very important, if this is not, each save changes will create new recored again again and again, even update a record will update it and hit save changes button after it will create a new record, This events will occur even there is no contro on duplication.
                    outputs = "Inserted";
                }
                catch (DbEntityValidationException ex)
                {
                    if (ex.InnerException.InnerException.Message.Contains("duplicate key"))
                        outputs = "duplicate";
                    else
                        outputs = ex.Message;
                }
                //entities.tblEquipments.
            }
            //db.PersonalDetails.Add(personaldetails);
            //db.SaveChanges();            
            return outputs;
        }

        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpPost]
        public string UpdateCustomer(List<CustomerViewModel> Custom)
        {
            if (!ModelState.IsValid)
            {
                return "Error in input data";
            }
            //Custom = Custom.Where(x => x.CustomerId == Custom.First().CustomerId).ToList();
            
            string outputs = "";
            BCR_CustomerEnt ent = new BCR_CustomerEnt();
            var nif = Custom.First().CustomerId;
            var a = ent.Customers.FirstOrDefault(f => f.CustomerId == nif);
            if (a != null)
                if (a.CustomerId != Custom.First().CustomerId)
                    outputs = "duplicate";

            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {                
                if (outputs != "duplicate")
                    try
                    {
                        var entity = new Customer();
                        entity.CustomerId = Convert.ToInt32(Custom.First().CustomerId);                        
                        entity.Name = Custom.First().Name;
                        entity.LastName = Custom.First().LastName;
                        entity.RegNumber = Custom.First().RegNumber;
                        entity.EconomicCode = Custom.First().EconomicCode;
                        entity.CustomerTypeId = Custom.First().CustomerTypeId;
                        entity.RealLegalId = Custom.First().RealLegalId;
                        entity.RegLocation = Custom.First().RegLocation;
                        entity.StabDate = Custom.First().StabDate;
                        entity.StaffNo = Custom.First().StaffNo;
                        entity.CEOName = Custom.First().CEOName;
                        entity.MainActDescr = Custom.First().MainActDescr;
                        entity.IndustryAct = Custom.First().IndustryAct;
                        //entity.InterestStatus = (Custom.First().InterestStatus == null | Custom.First().InterestStatus == "" | Custom.First().InterestStatus == "-") ? "-" : Custom.First().InterestStatus;

                        entities.Customers.Attach(entity);
                        entities.Entry(entity).State = EntityState.Modified;
                        entities.SaveChanges();
                        outputs = "Updated";
                    }
                    catch (Exception ex)
                    {
                        if (ex.InnerException.InnerException != null)
                            if (ex.InnerException.InnerException.Message.Contains("duplicate key"))
                                outputs = "duplicate";
                            else
                                outputs = ex.Message;
                    }
                //entities.tblEquipments.
            }
            //db.PersonalDetails.Add(personaldetails);
            //db.SaveChanges();            
            return outputs;
        }

        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpPost]
        public string DestroyCustomer(List<CustomerViewModel> Custom)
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
                    var entity = new Customer();
                    
                    entity.CustomerId = Convert.ToInt32(Custom.First().CustomerId);
                                        
                    entities.Customers.Attach(entity);
                    entities.Customers.Remove(entity);                    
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
        public string InsertCustomerRequest(List<Int64> id)
        {
            Int64 customerId = id[0];
            string output = "";
            try
            {
                using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
                {                    
                    var ent = entities.CustomerRequests.FirstOrDefault(x => x.CustomerId == customerId);  //RequestId shoud be added to this in the future!
                    if (ent == null)
                    {
                        var entity = new CustomerRequest();
                        entity.CustomerId = id[0];
                        entity.CreationDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
                        entity.InterestStatus = "در دست بررسی، تکمیل نشده";
                        entity.CEOStatusTypeId = 0;
                        entity.CEODecisionTypeId = 0;

                        entities.CustomerRequests.Add(entity);
                        entities.SaveChanges();
                        output = "Inserted";
                    }                    
                    else
                    {
                        ent.InterestStatus = "در دست بررسی، تکمیل نشده";
                        entities.SaveChanges();
                        output = "Updated";
                    }
                }
            }
            catch (Exception ex)
            {
                output = ex.Message;
            }
            return output;
        }

        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpPost]
        public string updateInterestStatus(List<string> id)
        {
            long cusId = Convert.ToInt64(id[0]);
            string output = "";                         
            try
            {
                using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
                {
                    var entity = entities.CustomerRequests.FirstOrDefault(x => x.CustomerId == cusId);  //RequestId shoud be added to this in the future!                    
                    if (entity != null)
                    {
                        entity.InterestStatus = "در دست بررسی، تکمیل نشده";                        
                        entities.SaveChanges();
                        output = "Updated";
                    }
                    else
                        output = "مشتری پیدا نشد.";
                }
            }
            catch (Exception ex)
            {
                output = ex.Message;
            }
            return output;
        }
        

        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpPost]
        public string UpdateCustomerRequest(List<string> id)
        {

            Int64 customerId = Convert.ToInt64(id[0]);
            string sendByWho = id[1];
            string status = id[2];
            string dscr = id[3];
            string output = "";
            try
            {
                using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
                {
                    var entity = entities.CustomerRequests.FirstOrDefault(x => x.CustomerId == customerId);  //RequestId shoud be added to this in the future!                    
                    if (entity != null)
                    {

                        /////////////////////////////////////Interest Confilict/////////////////////////                        
                        if (sendByWho == "MatchManager")
                        {
                            entity.InterestStatus = status;
                            entity.MatchManagerReportToCeoDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
                            entity.MatchManagerReportDescription = dscr;
                        }
                        else if (sendByWho == "CEO")
                        {
                            entity.InterestStatus = status;
                            entity.CEOStatusDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
                            entity.CEODescription = dscr;
                        }
                        ///////////////////////////////////Feasability////////////////////////////////
                        else if (sendByWho == "RankingManager")
                        {
                            entity.RankManagerReportToCeoDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
                            entity.RankManagerReportDescription = dscr;
                        }
                        else if (sendByWho == "CEOFeas")
                        {
                            int ceoStatus = Convert.ToInt32(id[4]);
                            int ceoDecision = Convert.ToInt32(id[5]);
                            entity.CEOFeasStatusDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
                            entity.CEOFeasDescription = dscr;
                            entity.CEOFeasStatusTypeId = ceoStatus;
                            entity.CEOFeasDecisionTypeId = ceoDecision;
                            entity.CEOFeasDecisionDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
                        }
                        entities.SaveChanges();
                        output = "Updated";
                    }
                    else if (sendByWho == "RankingManager")
                    {                        
                        var ent = new CustomerRequest();
                        ent.CustomerId = customerId;
                        ent.CreationDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
                        ent.RankManagerReportToCeoDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
                        ent.RankManagerReportDescription = dscr;
                        ent.CEOFeasStatusTypeId = 0;
                        ent.CEOFeasDecisionTypeId = 0;

                        entities.CustomerRequests.Add(ent);
                        entities.SaveChanges();
                        output = "Inserted";
                    }
                    else
                        output = "مشتری پیدا نشد.";
                }
            }
            catch (Exception ex)
            {
                output = ex.Message;
            }
            return output;
        }

        [Authorize(Roles = "Admin, Normal")]
        [AllowAnonymous]
        [HttpPost]
        public string updateCEO(List<CustomerRequest> Interest)
        {
            if (!ModelState.IsValid)
            {
                return "Error in input data";
            }

            long customerId = Convert.ToInt64(Interest.First().CustomerId);

            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var entity = entities.CustomerRequests.FirstOrDefault(x => x.CustomerId == customerId);  ///In the future CustomerRequest should be added
                entity.CEOStatusTypeId = Interest.First().CEOStatusTypeId;
                entity.CEODecisionTypeId = Interest.First().CEODecisionTypeId;
                entity.CEODescription = Interest.First().CEODescription;
                if (Interest.First().CEOStatusTypeId != null & Interest.First().CEOStatusTypeId !=0)
                    entity.CEOStatusDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
                if (Interest.First().CEODecisionTypeId != null & Interest.First().CEODecisionTypeId !=0)
                    entity.CEODecisionDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
                entities.SaveChanges();
                return "Updated";
            }
        }
    }
}
