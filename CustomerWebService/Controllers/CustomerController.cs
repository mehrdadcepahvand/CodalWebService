using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Web.Http;
using System.Data.Entity.Validation;
using UserWebService.Models;
using CustomerWebService.Models.Customer;
using System.Globalization;
using CustomerWebService.Extensions;
using CustomerWebService.Models;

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
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                entities.Configuration.LazyLoadingEnabled = false;
                entities.Configuration.AutoDetectChangesEnabled = false;
                var a = entities.vwCustomers.ToList();
                a = a.GroupBy(x => x.CustomerId).Select(x => x.First()).ToList();
                return a;
            }
        }

		//Example: http://localhost:4095/api/customer/get
		[AllowAnonymous]
		[Authorize(Roles = "Admin, Normal")]
		[HttpGet]
		public IEnumerable<vwCustomerLight> GetLight()
		{
			using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
			{
				entities.Configuration.LazyLoadingEnabled = false;
				entities.Configuration.AutoDetectChangesEnabled = false;
				var a = entities.vwCustomerLights.ToList();
				a = a.GroupBy(x => x.CustomerId).Select(x => x.First()).ToList();
				return a;
			}
		}

		//Example: http://localhost:4095/api/customer/GetDefaultSaleNote
		[AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<DefaultSaleNote> GetDefaultSaleNote()
        {
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var a = entities.DefaultSaleNotes.ToList();                
                return a;
            }
        }

        [AllowAnonymous]
        // GET: ContractAttach
        //Example: http://localhost:4096/api/contractAction/GetSaleNote
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<CustomerRequestSaleNote> GetSaleNote(string id)
        {
            int? Id = Convert.ToInt32(id);
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var a = entities.CustomerRequestSaleNotes.Where(x=>x.RequestId == Id).ToList();
                return a;
            }
        }

        //Example: http://localhost:4095/api/customer/GetByCustomerId
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwCustomer> GetByCustomerId(string Id)
        {
            //long cusId = Convert.ToInt64(Id);
            var cus_id = Id;
            var req_id = "";
            if (Id.Contains('_'))
            {
                cus_id = Id.Split('_')[0];
                req_id = Id.Split('_')[1];
            }
            Int64 cusId = Convert.ToInt64(cus_id);
            Int32 reqId = 0;
            if (!string.IsNullOrEmpty(req_id) & req_id.ToLower() != "null")
                reqId = Convert.ToInt32(req_id);
            List<vwCustomer> a = new List<vwCustomer>();
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                if (reqId != 0)
                    a = entities.vwCustomers.Where(x => x.RequestId == reqId).ToList();
                else
                    a = entities.vwCustomers.Where(x=>x.CustomerId==cusId).ToList();
                a = a.GroupBy(x => x.CustomerId).Select(x => x.First()).ToList();
                return a;
            }            
        }        

        //Example: http://localhost:4095/api/customer/GetByExterUser
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwCustom> GetByExterUser(string Id)
        {
            var identity = (ClaimsIdentity)User.Identity;
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var a = entities.vwCustoms.Where(x=>x.ExternalUserId==Id).ToList().OrderBy(o => o.CreationDate);
                return a;
            }
        }


        //Example: http://localhost:4095/api/customer/GetExternalUserByCustomerId
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public string GetExternalUserByCustomerId(string Id)
        {
            long customerId = Convert.ToInt64(Id);
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var a = entities.Customers.FirstOrDefault(x => x.CustomerId == customerId);
                string mobile = a.ExternalUserId;                               
                return mobile;
            }
        }

        //Example: http://localhost:4095/api/customer/GetIndustry
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwIndustry> GetIndustry()
        {
            var identity = (ClaimsIdentity)User.Identity;
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var a = entities.vwIndustries.ToList().OrderBy(o => o.Industry);
                return a;
            }
        }

        //Example: http://localhost:4095/api/customer/GetCustomerSatisfactionGroup
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwCustomerSatisfactionGroup> GetCustomerSatisfactionGroup()
        {            
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var a = entities.vwCustomerSatisfactionGroups.ToList().OrderBy(o => o.GroupId);
                return a;
            }
        }

        //Example: http://localhost:4095/api/customer/GetCustomerSatisfactionQuestion
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwCustomerSatisfactionQuestion> GetCustomerSatisfactionQuestion()
        {
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var a = entities.vwCustomerSatisfactionQuestions.ToList().OrderBy(o => o.QuestionId);
                return a;
            }
        }

        //Example: http://localhost:4095/api/customer/getCustomerRequest
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwCustomerRequest> getCustomerRequest(string Id)
        {
            Int64 cusId = Convert.ToInt64(Id.Split(',')[0]);
            Int32 requestId = Convert.ToInt32(Id.Split(',')[1]);
            var identity = (ClaimsIdentity)User.Identity;
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var a = entities.vwCustomerRequests.Where(x => x.CustomerId == cusId & x.RequestId == requestId).ToList();
                return a;
            }
        }

		//Example: http://localhost:4095/api/customer/GetRequestFSAttachByRequestId
		[AllowAnonymous]
		[Authorize(Roles = "Admin, Normal")]
		[HttpGet]
		public IEnumerable<vwCustomerRequestAttach> GetRequestFSAttachByRequestId(int Id)
		{
			using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
			{
                var a = entities.vwCustomerRequestAttaches.Where(x => x.RequestId == Id & x.Type == "FS").ToList();
				return a;
			}
		}

		//Example: http://localhost:4095/api/customer/GetRequestBoardReportAttachByRequestId
		[AllowAnonymous]
		[Authorize(Roles = "Admin, Normal")]
		[HttpGet]
		public IEnumerable<vwCustomerRequestAttach> GetRequestBoardReportAttachByRequestId(int Id)
		{
			using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
			{
				var a = entities.vwCustomerRequestAttaches.Where(x => x.RequestId == Id & x.Type == "BoardReport").ToList();
				return a;
			}
		}

		//Example: http://localhost:4095/api/customer/GetRequestAttachsByRequestId
		[AllowAnonymous]
		[Authorize(Roles = "Admin, Normal")]
		[HttpGet]
		public IEnumerable<vwCustomerRequestAttach> GetRequestAttachsByRequestId(int Id)
		{
			using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
			{
				var a = entities.vwCustomerRequestAttaches.Where(x => x.RequestId == Id).ToList();
				return a;
			}
		}

		//Example: http://localhost:4095/api/customer/GetAllCustomerRequests
		[AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwCustomerRequest> GetAllCustomerRequests(string Id)
        {
            Int64 cusId;
            if (Id.Contains(","))
                cusId = Convert.ToInt64(Id.Split(',')[0]);
            else
                cusId = Convert.ToInt64(Id);
            var identity = (ClaimsIdentity)User.Identity;
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var a = entities.vwCustomerRequests.Where(x => x.CustomerId == cusId).ToList();
                return a;
            }
        }
        

        //Example: http://localhost:4095/api/customer/getCustomerRequestByReqId
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwCustomerRequest> getCustomerRequestByReqId(string Id)
        {
            Int64 reqId = Convert.ToInt64(Id);
            //Int32 requestId = Convert.ToInt32(customerId.Split(',')[1]);  in the future
            var identity = (ClaimsIdentity)User.Identity;
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var a = entities.vwCustomerRequests.Where(x => x.RequestId == reqId).ToList();
                return a;
            }
        }

        //Example: http://localhost:4095/api/customer/getCustomerRequestAll
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwCustomerRequest> getCustomerRequestAll(string id)
        {
            List<vwCustomerRequest> a = new List<vwCustomerRequest>();
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                entities.Configuration.LazyLoadingEnabled = false;
				entities.Configuration.AutoDetectChangesEnabled = false;
				PersianCalendar pc = new PersianCalendar();
                string fromDate = id.Split(',')[0];
                string toDate = id.Split(',')[1];
                var ReqStat = id.Split(',')[2];
                var ReqSubject = id.Split(',')[3];

                a = entities.vwCustomerRequests.ToList();

                if (ReqSubject != "" & ReqSubject != "0")
                {
                    int? reqsub = Convert.ToInt32(ReqSubject);
                    a = a.Where(x => x.RequestSubjectId == reqsub).ToList();
                }

                if (ReqStat != "" & ReqStat != "0")
                    a = a.Where(x => x.RequestStatus == ReqStat).ToList();
                
                if (fromDate != "")
                {
                    fromDate = fromDate.Replace("-", "/");
                    var fromDateDate = new DateTime(Convert.ToInt32(fromDate.Split('/')[0]), Convert.ToInt32(fromDate.Split('/')[1]), Convert.ToInt32(fromDate.Split('/')[2]), pc);
                    a = a.Where(w => new DateTime(Convert.ToInt32(w.CreationDate.Split('/')[0]), Convert.ToInt32(w.CreationDate.Split('/')[1]), Convert.ToInt32(w.CreationDate.Split('/')[2]), pc) >= fromDateDate).ToList();
                }
                if (toDate != "")
                {
                    toDate = toDate.Replace("-", "/");
                    var toDateDate = new DateTime(Convert.ToInt32(toDate.Split('/')[0]), Convert.ToInt32(toDate.Split('/')[1]), Convert.ToInt32(toDate.Split('/')[2]), pc);
                    a = a.Where(w => new DateTime(Convert.ToInt32(w.CreationDate.Split('/')[0]), Convert.ToInt32(w.CreationDate.Split('/')[1]), Convert.ToInt32(w.CreationDate.Split('/')[2]), pc) <= toDateDate).ToList();
                }
            }
            return a;
        }

        //Example: http://localhost:4095/api/customer/getCustomerRequestAllForExp
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwCustomerRequest> getCustomerRequestAllForExp(string id)
        {
            List<vwCustomerRequest> a = new List<vwCustomerRequest>();
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                if (string.IsNullOrEmpty(id) | id == "," | id.Split(',').Count() > 2)
                    a = entities.vwCustomerRequests.ToList();
                else
                {
                    PersianCalendar pc = new PersianCalendar();
                    string fromDate = id.Split(',')[0];
                    string toDate = id.Split(',')[1];
                    //a = entities.vwCustomerRequests.Where(x => x.RequestStatus == "2").ToList();  ////پذیرفته-پیش قرارداد
                    if (fromDate != "")
                    {
                        fromDate = fromDate.Replace("-", "/");
                        var fromDateDate = new DateTime(Convert.ToInt32(fromDate.Split('/')[0]), Convert.ToInt32(fromDate.Split('/')[1]), Convert.ToInt32(fromDate.Split('/')[2]), pc);
                        a = a.Where(w => new DateTime(Convert.ToInt32(w.CreationDate.Split('/')[0]), Convert.ToInt32(w.CreationDate.Split('/')[1]), Convert.ToInt32(w.CreationDate.Split('/')[2]), pc) >= fromDateDate).ToList();
                    }
                    if (toDate != "")
                    {
                        toDate = toDate.Replace("-", "/");
                        var toDateDate = new DateTime(Convert.ToInt32(toDate.Split('/')[0]), Convert.ToInt32(toDate.Split('/')[1]), Convert.ToInt32(toDate.Split('/')[2]), pc);
                        a = a.Where(w => new DateTime(Convert.ToInt32(w.CreationDate.Split('/')[0]), Convert.ToInt32(w.CreationDate.Split('/')[1]), Convert.ToInt32(w.CreationDate.Split('/')[2]), pc) <= toDateDate).ToList();
                    }
                }
            }
            return a;
        }

        //Example: http://localhost:4095/api/customer/getCustomerSatisficationAnswers
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwCustomerSatisfaction> getCustomerSatisficationAnswers(string id)
        {
            List<vwCustomerSatisfaction> a = new List<vwCustomerSatisfaction>();
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {                                
                    PersianCalendar pc = new PersianCalendar();
                    string fromDate = id.Split(',')[0];
                    string toDate = id.Split(',')[1];

                    a = entities.vwCustomerSatisfactions.ToList();   //.Where(x=>x.AnswerType== "عمومی")
                if (fromDate != "")
                    {
                        fromDate = fromDate.Replace("-", "/");
                        var fromDateDate = new DateTime(Convert.ToInt32(fromDate.Split('/')[0]), Convert.ToInt32(fromDate.Split('/')[1]), Convert.ToInt32(fromDate.Split('/')[2]), pc);
                        a = a.Where(w => new DateTime(Convert.ToInt32(w.ChangeDate.Split('/')[0]), Convert.ToInt32(w.ChangeDate.Split('/')[1]), Convert.ToInt32(w.ChangeDate.Split('/')[2]), pc) >= fromDateDate).ToList();
                    }
                    if (toDate != "")
                    {
                        toDate = toDate.Replace("-", "/");
                        var toDateDate = new DateTime(Convert.ToInt32(toDate.Split('/')[0]), Convert.ToInt32(toDate.Split('/')[1]), Convert.ToInt32(toDate.Split('/')[2]), pc);
                        a = a.Where(w => new DateTime(Convert.ToInt32(w.ChangeDate.Split('/')[0]), Convert.ToInt32(w.ChangeDate.Split('/')[1]), Convert.ToInt32(w.ChangeDate.Split('/')[2]), pc) <= toDateDate).ToList();
                    }                
            }
            return a;
        }

        //Example: http://localhost:4095/api/customer/getCustomerSatisficationAnswersGrouped
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwCustomerSatisfactionGrouped> getCustomerSatisficationAnswersGrouped(string id)
        {
            IEnumerable<vwCustomerSatisfactionGrouped> a = new List<vwCustomerSatisfactionGrouped>();
            IEnumerable<vwCustomerSatisfactionGrouped> Final = new List<vwCustomerSatisfactionGrouped>();
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                PersianCalendar pc = new PersianCalendar();
                var count = id.Split(',').Count();
                string fromMonth = id.Split(',')[0];
                string fromYear = id.Split(',')[1];
                string toMonth = id.Split(',')[2];
                string toYear = id.Split(',')[3];

                int group1 = 0;
                int group2 = 0;
                int group3 = 0;

                if (count > 4)
                    group1 = Convert.ToInt32(id.Split(',')[4]);
                if (count > 5)
                    group2 = Convert.ToInt32(id.Split(',')[5]);
                if (count > 6)
                    group3 = Convert.ToInt32(id.Split(',')[6]);

                a = entities.vwCustomerSatisfactionGroupeds.Where(x=>x.GroupId != null & x.AnswerTypeId != null).ToList();   //.Where(x=>x.AnswerType== "عمومی")                
                if (fromMonth != "" & fromYear != "")
                {
                    var fromDateDate = new DateTime(Convert.ToInt32(fromYear), Convert.ToInt32(fromMonth), 1, pc);
                    a = a.Where(w => new DateTime(Convert.ToInt32(w.ChangeDate.Split('/')[0]), Convert.ToInt32(w.ChangeDate.Split('/')[1]), Convert.ToInt32(w.ChangeDate.Split('/')[2]), pc) >= fromDateDate).ToList();
                }
                if (toMonth != "" & toYear != "")
                {
                    var toDateDate = new DateTime(Convert.ToInt32(toYear), Convert.ToInt32(toMonth), 1, pc).AddMonths(1).AddDays(-1);
                    a = a.Where(w => new DateTime(Convert.ToInt32(w.ChangeDate.Split('/')[0]), Convert.ToInt32(w.ChangeDate.Split('/')[1]), Convert.ToInt32(w.ChangeDate.Split('/')[2]), pc) <= toDateDate).ToList();
                }

                if (group1 != 0)
                    Final = Final.Concat(a.Where(x => x.GroupId == group1).ToList());
                if (group2 != 0)
                    Final = Final.Concat(a.Where(x => x.GroupId == group2).ToList());
                if (group3 != 0)
                    Final = Final = Final.Concat(a.Where(x => x.GroupId == group3).ToList());
                
            }
            return Final;
        }

        //Example: http://localhost:4095/api/customer/GetCustomerSatisfactionParticipantsNo
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public int GetCustomerSatisfactionParticipantsNo(string id)
        {            
            int count = 0;
            List<CustomerSatisfactionAnswer> a = new List<CustomerSatisfactionAnswer>();
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                PersianCalendar pc = new PersianCalendar();

                string fromDate = "", toDate = ""; ;

                if (!string.IsNullOrEmpty(id))
                {
                    fromDate = id.Split(',')[0];
                    toDate = id.Split(',')[1];
                }

                a = entities.CustomerSatisfactionAnswers.ToList();
                if (fromDate != "")
                {
                    fromDate = fromDate.Replace("-", "/");
                    var fromDateDate = new DateTime(Convert.ToInt32(fromDate.Split('/')[0]), Convert.ToInt32(fromDate.Split('/')[1]), Convert.ToInt32(fromDate.Split('/')[2]), pc);
                    a = a.Where(w => new DateTime(Convert.ToInt32(w.ChangeDate.Split('/')[0]), Convert.ToInt32(w.ChangeDate.Split('/')[1]), Convert.ToInt32(w.ChangeDate.Split('/')[2]), pc) >= fromDateDate).ToList();
                }
                if (toDate != "")
                {
                    toDate = toDate.Replace("-", "/");
                    var toDateDate = new DateTime(Convert.ToInt32(toDate.Split('/')[0]), Convert.ToInt32(toDate.Split('/')[1]), Convert.ToInt32(toDate.Split('/')[2]), pc);
                    a = a.Where(w => new DateTime(Convert.ToInt32(w.ChangeDate.Split('/')[0]), Convert.ToInt32(w.ChangeDate.Split('/')[1]), Convert.ToInt32(w.ChangeDate.Split('/')[2]), pc) <= toDateDate).ToList();
                }

                var b = a.GroupBy(g => g.ContractNo).Select(x => x.FirstOrDefault()).ToList();
                count = b.Count();
            }
            return count;
        }

        //Example: http://localhost:4095/api/customer/getCustomerSatisficationQuestionTypes
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwCustomerSatisfactionQuestion> getCustomerSatisficationQuestionTypes()
        {            
            List<vwCustomerSatisfactionQuestion> a = new List<vwCustomerSatisfactionQuestion>();
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())               
                a = entities.vwCustomerSatisfactionQuestions.ToList();
            
            return a;
        }

		//Example: http://localhost:4095/api/customer/getCustomerSatisPerMarketStaff
		[AllowAnonymous]
		[Authorize(Roles = "Admin, Normal")]
		[HttpGet]
		public IEnumerable<vwCustomerSatisfactionAnswersMarkentingStaff> getCustomerSatisPerMarketStaff(string id)
		{
			PersianCalendar pc = new PersianCalendar();
			string fromDate = id.Split(',')[0];
			string toDate = id.Split(',')[1];
			List<vwCustomerSatisfactionAnswersMarkentingStaff> a = new List<vwCustomerSatisfactionAnswersMarkentingStaff>();
			using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
				a = entities.vwCustomerSatisfactionAnswersMarkentingStaffs.ToList();
			if (fromDate != "")
			{
				fromDate = fromDate.Replace("-", "/");
				var fromDateDate = new DateTime(Convert.ToInt32(fromDate.Split('/')[0]), Convert.ToInt32(fromDate.Split('/')[1]), Convert.ToInt32(fromDate.Split('/')[2]), pc);
				a = a.Where(w => new DateTime(Convert.ToInt32(w.ContractDate.Split('/')[0]), Convert.ToInt32(w.ContractDate.Split('/')[1]), Convert.ToInt32(w.ContractDate.Split('/')[2]), pc) >= fromDateDate).ToList();
			}
			if (toDate != "")
			{
				toDate = toDate.Replace("-", "/");
				var toDateDate = new DateTime(Convert.ToInt32(toDate.Split('/')[0]), Convert.ToInt32(toDate.Split('/')[1]), Convert.ToInt32(toDate.Split('/')[2]), pc);
				a = a.Where(w => new DateTime(Convert.ToInt32(w.ContractDate.Split('/')[0]), Convert.ToInt32(w.ContractDate.Split('/')[1]), Convert.ToInt32(w.ContractDate.Split('/')[2]), pc) <= toDateDate).ToList();
			}
			return a;
		}

		//Example: http://localhost:4095/api/customer/getCustomerSatisficationAnswerTypes
		[AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwCustomerSatisfactionAnswerType> getCustomerSatisficationAnswerTypes()
        {            
            List<vwCustomerSatisfactionAnswerType> a = new List<vwCustomerSatisfactionAnswerType>();
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())            
                a = entities.vwCustomerSatisfactionAnswerTypes.ToList();
            
            return a;
        }

        //Example: http://localhost:4095/api/customer/getCustomerRequestAllCount
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public string getCustomerRequestAllCount(string id)
        {            
            List<vwCustomerRequest> a = new List<vwCustomerRequest>();
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                if (string.IsNullOrEmpty(id) | id == ",")
                    a = entities.vwCustomerRequests.ToList();
                else
                {
                    PersianCalendar pc = new PersianCalendar();
                    string fromDate = id.Split(',')[0];
                    string toDate = id.Split(',')[1];
                    string type = id.Split(',')[2];
                    if (type == "0")
                        a = entities.vwCustomerRequests.Where(x => x.RequestSubjectId == 8 & x.RequestStatus == "2").ToList();  ////پذیرفته-پیش قرارداد صمت
                    else if (type == "1")
                        a = entities.vwCustomerRequests.Where(x => x.RequestSubjectId == 6 & x.StockFundMgrNatId != null & x.RequestStatus == "2").ToList();  ////پذیرفته-پیش قرارداد صندوقها
                    if (fromDate != "")
                    {
                        fromDate = fromDate.Replace("-", "/");
                        var fromDateDate = new DateTime(Convert.ToInt32(fromDate.Split('/')[0]), Convert.ToInt32(fromDate.Split('/')[1]), Convert.ToInt32(fromDate.Split('/')[2]), pc);
                        a = a.Where(w => new DateTime(Convert.ToInt32(w.CreationDate.Split('/')[0]), Convert.ToInt32(w.CreationDate.Split('/')[1]), Convert.ToInt32(w.CreationDate.Split('/')[2]), pc) >= fromDateDate).ToList();
                    }
                    if (toDate != "")
                    {
                        toDate = toDate.Replace("-", "/");
                        var toDateDate = new DateTime(Convert.ToInt32(toDate.Split('/')[0]), Convert.ToInt32(toDate.Split('/')[1]), Convert.ToInt32(toDate.Split('/')[2]), pc);
                        a = a.Where(w => new DateTime(Convert.ToInt32(w.CreationDate.Split('/')[0]), Convert.ToInt32(w.CreationDate.Split('/')[1]), Convert.ToInt32(w.CreationDate.Split('/')[2]), pc) <= toDateDate).ToList();
                    }
                }
            }            
            return Convert.ToString(a.Count());
        }

        //Example: http://localhost:4095/api/customer/getWhoSignFunOrFundMgr
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<WhoSignFundOrFundMgr> getWhoSignFunOrFundMgr()
        {
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var a = entities.WhoSignFundOrFundMgrs.ToList();
                return a;
            }
        }

        //Example: http://localhost:4095/api/customer/getApplicantMobileByContractNo
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public vwCustomerReqForApplicantMobile getApplicantMobileByContractNo(string Id)
        {
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var a = entities.vwCustomerReqForApplicantMobiles.FirstOrDefault(x => x.ContractNo == Id);
                return a;
            }
        }

        //Example: http://localhost:4095/api/customer/getCustomerRequestByContractNo
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwCustomerRequest> getCustomerRequestByContractNo(string Id)
        {
            List<string> contracts = Id.Split(',').ToList();
            List<vwCustomerRequest> finalList = new List<vwCustomerRequest>();
            List<vwCustomerRequest> temp = new List<vwCustomerRequest>();
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                foreach (var item in contracts)
                {
                    temp.Clear();
                    temp = entities.vwCustomerRequests.Where(x => x.ContractNo == item).ToList();
                    foreach (var it in temp)
                        finalList.Add(it);
                }
                return finalList;
            }
        }
        

        //Example: http://localhost:4095/api/customer/getApplicantMobileByRequestId
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public vwCustomerRequest getApplicantMobileByRequestId(string Id)
        {
            Int32 req = Convert.ToInt32(Id);
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var a = entities.vwCustomerRequests.FirstOrDefault(x => x.RequestId == req);
                return a;
            }
        }


        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpPost]
        public string CancelStatusUpdate(vwCustomerRequest cusReq)
        {
            string outputs = "";
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                try
                {
                    var entity = entities.CustomerRequests.FirstOrDefault(f => f.RequestId == cusReq.RequestId & f.CustomerId == cusReq.CustomerId);
                    if (entity != null)
                    {
                        entity.RequestStatus = "1";  ///در دست بررسی
                        entity.RequestStatusBy = cusReq.RequestStatusBy;
                        entity.RequestStatusDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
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
        public string UpdateCustomerRequestAll(List<CustomerRequestViewModel> Custom)
        {            
            string outputs = "";
            var nif = Custom.First().RequestId;
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                try
                {
                    var entity = entities.CustomerRequests.FirstOrDefault(f => f.RequestId == nif);
                    if (entity != null)
                    {
                        if (entity.RequestId != Custom.First().RequestId)
                            outputs = "duplicate";
                        else
                        {
                            entity.RequestSubjectId = Custom.First().RequestSubjectId;
                            if (Custom.First().RequestSubjectId == 8)
                                entity.RequestTypeId = 5;
                            else
                                entity.RequestTypeId = Custom.First().RequestTypeId;
                            entity.StaffNoForRequest = Custom.First().StaffNoForRequest;
                            entity.TurnOverForRequest = Custom.First().TurnOverForRequest;
                            entity.RequestStatus = Custom.First().RequestStatus;
                            entity.RequestStatusBy = Custom.First().RequestStatusBy;
                            entity.RequestStatusDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
                            entity.ApplicantName = Custom.First().ApplicantName;
                            entity.ApplicantMobile = Custom.First().ApplicantMobile;
                            entity.RankingDeterminSugFee = Custom.First().RankingDeterminSugFee;
                            entity.RankMonitoringSugFee = Custom.First().RankMonitoringSugFee;
                            entity.StockRankingSugFee = Custom.First().StockRankingSugFee;
                            entity.Discount = Custom.First().Discount;
                            entity.IndustryTypeId = Custom.First().IndustryTypeId;
                            entity.MainActDescr = Custom.First().MainActDescr;
                            entity.ContractSAMTImportExportTypeId = Custom.First().ContractSAMTImportExportTypeId;
                            long? a = (Custom.First().RankingDeterminSugFee == null) ? 0 : Custom.First().RankingDeterminSugFee;
                            long? b = (Custom.First().RankMonitoringSugFee == null) ? 0 : Custom.First().RankMonitoringSugFee;
                            long? c = (Custom.First().StockRankingSugFee == null) ? 0 : Custom.First().StockRankingSugFee;
                            long? d = (Custom.First().Discount == null) ? 0 : Custom.First().Discount;
                            if ((a + b + c - d) != 0)
                                entity.ContractSugFee = a + b + c - d;
                            //entity.CreationDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
                            entities.SaveChanges();
                            outputs = "Updated";
                        }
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

                ///Adding row to RequestReference                                
                try
                {
                    var refEntity = new RequestReference
                    {
                        RequestId = Custom.First().RequestId,
                        ReferencedTo = Custom.First().ReferencedTo,
                        ReferencedBy = Custom.First().ReferencedBy,
                        ReferenceDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"))
                    };

                    entities.RequestReferences.Add(refEntity);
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
            }
            return outputs;
        }

        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpPost]
        public string UpdateCustomerRequestStatus(List<CustomerRequestViewModel> Custom)
        {
            string outputs = "";
            var nif = Custom.First().RequestId;
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                try
                {
                    var entity = entities.CustomerRequests.FirstOrDefault(f => f.RequestId == nif);
                    if (entity != null)
                    {
                        if (entity.RequestId != Custom.First().RequestId)
                            outputs = "duplicate";
                        else
                        {
                            entity.RequestStatus = Custom.First().RequestStatus;
                            entity.RequestStatusBy = Custom.First().RequestStatusBy;
                            entity.RequestStatusDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
                            entities.SaveChanges();
                            outputs = "Updated";
                        }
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

        //Example: http://localhost:4095/api/customer/getCustomerRequestByExtUser
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwCustomerRequest> getCustomerRequestByExtUser(string Id)
        {
            var one = Id.Substring(0, 1);
            var two = Id.Substring(0, 2);

            string MobileWithoutZero = "", MobileWithZero = "";
            if (one == "9")
            {
                MobileWithoutZero = Id;
                MobileWithZero = "0" + Id;
            }
            if (two == "09")
            {
                MobileWithoutZero = Id.Substring(1, Id.Length - 1);
                MobileWithZero = Id;
            }
                var identity = (ClaimsIdentity)User.Identity;
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var a = entities.vwCustomerRequests.Where(x => x.ExternalUserId == MobileWithZero | x.ExternalUserId == MobileWithoutZero).ToList();
                return a;
            }
        }

		//Example: http://localhost:4095/api/customer/getLightCustomerRequestByExtUser
		[AllowAnonymous]
		[Authorize(Roles = "Admin, Normal")]
		[HttpGet]
		public IEnumerable<vwCustomerRequestLight> getLightCustomerRequestByExtUser(string Id)
		{
			var one = Id.Substring(0, 1);
			var two = Id.Substring(0, 2);

			string MobileWithoutZero = "", MobileWithZero = "";
			if (one == "9")
			{
				MobileWithoutZero = Id;
				MobileWithZero = "0" + Id;
			}
			if (two == "09")
			{
				MobileWithoutZero = Id.Substring(1, Id.Length - 1);
				MobileWithZero = Id;
			}
			var identity = (ClaimsIdentity)User.Identity;
			using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
			{
				var a = entities.vwCustomerRequestLights.Where(x => x.ExternalUserId == MobileWithZero | x.ExternalUserId == MobileWithoutZero).ToList();
				return a;
			}
		}

        //Example: http://localhost:4095/api/customer/getLightCustomerRequestByContractNo
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwCustomerRequestLight> getLightCustomerRequestByContractNo(string Id)
        {
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var a = entities.vwCustomerRequestLights.Where(x => x.ContractNo == Id).ToList();
                return a;
            }
        }

        //Example: http://localhost:4095/api/customer/getCustomerRequestByExtUserCustomer
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwCustomerRequest> getCustomerRequestByExtUserCustomer(string Id)
        {
            var extUser = Id.Split(',')[0];
            var one = extUser.Substring(0, 1);
            var two = extUser.Substring(0, 2);

            string MobileWithoutZero = "", MobileWithZero = "";
            if (one == "9")
            {
                MobileWithoutZero = extUser;
                MobileWithZero = "0" + extUser;
            }
            if (two == "09")
            {
                MobileWithoutZero = extUser.Substring(1, extUser.Length - 1);
                MobileWithZero = extUser;
            }
            var cusId = Convert.ToInt64(Id.Split(',')[1]);
            var identity = (ClaimsIdentity)User.Identity;
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var a = entities.vwCustomerRequests.Where(x => (x.ExternalUserId == MobileWithZero | x.ExternalUserId == MobileWithoutZero) & x.CustomerId == cusId).ToList();
                return a;
            }
        }

        //Example: http://localhost:4095/api/customer/getShareHolders
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwShareholder> getShareHolders(string Id)
        {
            var cus_id = Id;
            var req_id = "";
            if (Id.Contains('_'))
            {
                cus_id = Id.Split('_')[0];
                req_id = Id.Split('_')[1];
            }
            Int64 cusId = Convert.ToInt64(cus_id);
            Int32 reqId = 0;
            if (!string.IsNullOrEmpty(req_id) & req_id.ToLower() != "null")
                reqId = Convert.ToInt32(req_id);
            List<vwShareholder> a = new List<vwShareholder>();
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                if (reqId != 0)
                    a = entities.vwShareholders.Where(x => x.RequestId == reqId).ToList();
                else
                    a = entities.vwShareholders.Where(x => x.CustomerId == cusId).ToList();                
                return a;
            }
        }

        //Example: http://localhost:4095/api/customer/GetShareHoldersByRequest
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwShareholder> GetShareHoldersByRequest(string Id)
        {
            Int64 reqId = Convert.ToInt32(Id);
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var a = entities.vwShareholders.Where(x => x.RequestId == reqId).ToList();
                return a;
            }
        }

        //Example: http://localhost:4095/api/customer/getSignatureOwnersByCellPhone
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]  //Very Very Important: Roles of user in user table (SQL SERVER) shoud be the same as Roles herer: Admin or Normal
        [HttpGet]
        public IEnumerable<vwSignatureOwner> getSignatureOwnersByCellPhone(string id)
        {
            var mobileNo = id.Split(',')[0];
            var one = id.Substring(0, 1);
            var two = id.Substring(0, 2);
            var pass = id.Split(',')[1];
            List<vwSignatureOwner> s = new List<vwSignatureOwner>();
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                if (one == "9")
                    s = entities.vwSignatureOwners.Where(x => x.CellPhone == mobileNo | x.CellPhone == ("0" + mobileNo)).ToList();

                if (two == "09")
                    s = entities.vwSignatureOwners.Where(x => x.CellPhone == mobileNo | x.CellPhone == mobileNo.Substring(1, mobileNo.Length - 1)).ToList();
            }

            return s;
        }

		//Example: http://localhost:4095/api/customer/getSignatureOwners
		[AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwSignatureOwner> getSignatureOwners(string Id)
        {
            var cus_id = Id;
            var req_id = "";            
            if (Id.Contains('_'))
            {
                cus_id = Id.Split('_')[0];
                req_id = Id.Split('_')[1];
            }
            else cus_id = Id;
            Int64 cusId = Convert.ToInt64(cus_id);
            Int32 reqId = 0;
            if (!string.IsNullOrEmpty(req_id) & req_id.ToLower() != "null")
                reqId = Convert.ToInt32(req_id);
            List<vwSignatureOwner> a = new List<vwSignatureOwner>();
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                if (reqId != 0)
                     a = entities.vwSignatureOwners.Where(x => x.RequestId == reqId).ToList();
                else
                    a = entities.vwSignatureOwners.Where(x => x.CustomerId == cusId).ToList();
                return a;
            }
        }

        //Example: http://localhost:4095/api/customer/GetSignatureOwnersByRequest
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwSignatureOwner> GetSignatureOwnersByRequest(string Id)
        {
            Int64 reqId = Convert.ToInt32(Id);
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var a = entities.vwSignatureOwners.Where(x => x.RequestId == reqId).ToList();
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

        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwCustomerLight> GetCustomers()
        {            
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {                
                var a = entities.vwCustomerLights.ToList();
                return a;
            }
        }

        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwCustomerLightPerType> GetRankingCustomers()
        {
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var a = entities.vwCustomerLightPerTypes.Where(x=>x.RequestSubjectId == 2 | 
                x.RequestSubjectId == 3 | x.RequestSubjectId == 5 | x.RequestSubjectId == 12).ToList();
                a = a.GroupBy(x => x.CustomerId).Select(x => x.First()).ToList();
                return a;
            }
        }

        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwCustomerLight> GetAllCustomers()
        {
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var a = entities.vwCustomerLights.ToList();
                a = a.GroupBy(x => x.CustomerId).Select(x => x.First()).ToList();
                return a;
            }
        }

        //Example: http://localhost:4095/api/customer/getDrpCusCont
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwDrpCustomerForContact> GetDrpCusCont()
        {
            var identity = (ClaimsIdentity)User.Identity;
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var a = entities.vwDrpCustomerForContacts.ToList().OrderBy(o => o.Name);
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

        //Example: http://localhost:4095/api/customer/GetByExternalUserId/09127799908
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public IEnumerable<vwCustomerForExtUser> GetByExternalUserId(string id)
        {
            var one = id.Substring(0, 1);
            var two = id.Substring(0, 2);
            List<vwCustomerForExtUser> cus = new List<vwCustomerForExtUser>();
            var identity = (ClaimsIdentity)User.Identity;
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {         
                if (one=="9")
                    cus = entities.vwCustomerForExtUsers.Where(e => e.ExternalUserId == id | e.ExternalUserId == ("0" + id)).ToList();
                if (two == "09")
                {
                    string s = id.Substring(1, id.Length - 1);
                    cus = entities.vwCustomerForExtUsers.Where(e => e.ExternalUserId == id | e.ExternalUserId == s).ToList();
                }
                return cus;
            }
        }

        //Example: http://localhost:4095/api/customer/GetByExternalUserId/09127799908
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public string GetCustomerSatisfactionDoneByContractNo(string id)
        {            
            List<CustomerSatisfactionDone> cus = new List<CustomerSatisfactionDone>();            
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {                
                cus = entities.CustomerSatisfactionDones.Where(e => e.ContractNo == id).ToList();
                var answered = entities.vwCustomerSatisfactions.Where(x => x.ContractNo == id & x.AnswerTypeId != null).ToList();
                if (cus.Count > 0 & answered.Count > 0)
                    return "yes";
                else
                    return "no";
            }
        }

        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpPost]
        ///http://localhost:4095/api/customer/InsertCustomerSatisfaction
        public string InsertCustomerSatisfaction(List<CustomerSatisfactionAnswerViewModel> Custom)
        {
            string contractNo = Custom.First().ContractNo;            
            string outputs = "";
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                try
                {
                    foreach (var item in Custom)
                        if (item.QuestionId <= 15)
                        {
                            var entity = new CustomerSatisfactionAnswer();
                            if (!string.IsNullOrEmpty(contractNo))
                            {
                                if (!string.IsNullOrEmpty(contractNo))
                                    entity.ContractNo = contractNo;
                                entity.QuestionId = item.QuestionId;
                                entity.AnswerTypeId = item.AnswerTypeId;
                                entity.ChangeDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
                                entities.CustomerSatisfactionAnswers.Add(entity);
                                entities.SaveChanges();
                                outputs = "Inserted";
                            }
                        }
                        else if (item.QuestionId == 16)
                        {
                            var entity = new CustomerSuggestion();
                            if (!string.IsNullOrEmpty(contractNo))
                                entity.ContractNo = contractNo;
                            entity.Suggestions = item.Suggestion;                            
                            entity.ChangeDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
                            entities.CustomerSuggestions.Add(entity);
                            entities.SaveChanges();
                            outputs = "Inserted";
                        }
                }
                catch (DbEntityValidationException ex)
                {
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
        ///http://localhost:4095/api/customer/InsertCustomerSatisfactionDone
        public string InsertCustomerSatisfactionDone(List<CustomerSatisfactionDone> Custom)
        {
            string contractNo = Custom.First().ContractNo;
            string outputs = "";
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                try
                {
                    var entity = new CustomerSatisfactionDone();
                    if (!string.IsNullOrEmpty(contractNo))
                    {
                        var entit = entities.CustomerSatisfactionDones.FirstOrDefault(f => f.ContractNo == contractNo);
                        if (entit == null) ///Insert
                        {
                            entity.ContractNo = contractNo;
                            entity.DoneDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
                            entities.CustomerSatisfactionDones.Add(entity);
                            entities.SaveChanges();
                            outputs = "Inserted";
                        }
                        else ///Update
                        {
                            entity.DoneDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
                            entities.SaveChanges();
                            outputs = "Updated";
                        }
                    }
                }
                catch (DbEntityValidationException ex)
                {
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
        ///http://localhost:4095/api/customer/InsertCustomerSMSLog
        public string InsertCustomerSMSLog(List<CustomerSMSLogViewModel> Custom)                                                
        {
            string contractNo = Custom.First().ContractNo;
            string requestId = Convert.ToString(Custom.First().RequestId);
            string outputs = "";
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                try
                {
                    var entity = new CustomerSMSLog();
                    if (!string.IsNullOrEmpty(contractNo) | !string.IsNullOrEmpty(requestId))
                    {
                        if (!string.IsNullOrEmpty(contractNo))
                            entity.ContractNo = contractNo;
                        else if (!string.IsNullOrEmpty(requestId))
                            entity.ContractNo = requestId;
                        entity.ApplicantMobile = Custom.First().ApplicantMobile;
                        entity.SMSContent1 = Custom.First().SMSContent1;
                        if (!string.IsNullOrEmpty(Custom.First().SMSContent2))
                            entity.SMSContent2 = Custom.First().SMSContent2;
                        entity.ActionTypeId = Custom.First().ActionTypeId;
                        if (!string.IsNullOrEmpty(Custom.First().Ret0))
                            entity.Ret0 = Custom.First().Ret0;
                        if (!string.IsNullOrEmpty(Custom.First().Ret1))
                            entity.Ret1 = Custom.First().Ret1;
                        if (!string.IsNullOrEmpty(Custom.First().Type))
                            entity.Type = Custom.First().Type;
                        if (!string.IsNullOrEmpty(Custom.First().UserId))
                            entity.UserId = Custom.First().UserId;
                        entity.SMSDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
                        entity.SMSTime = DateTime.Now.ToString("HH:mm:ss");
                        entities.CustomerSMSLogs.Add(entity);
                        entities.SaveChanges();
                        outputs = "Inserted";
                    }
                }
                catch (DbEntityValidationException ex)
                {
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
        ///http://localhost:4095/api/customer/InsertCustomerSMSLog
        public string InsertSaleNote(List<CustomerRequestSaleNoteViewModel> Custom)
        {            
            int? requestId = Custom.First().RequestId;
            string noteDate = Custom[0].NoteDateTime;
            string noteDscr = Custom[0].Description;
            string userId = Custom[0].UserID;
            string outputs = "";
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                try
                {
                    var entity = new CustomerRequestSaleNote();
                    if (requestId != null)
                    {                        
                        entity.RequestId = requestId;
                        entity.NoteDateTime = noteDate;
                        entity.Description = noteDscr;                        
                        if (!string.IsNullOrEmpty(Custom.First().UserID))
                            entity.UserID = userId;                        
                        entities.CustomerRequestSaleNotes.Add(entity);
                        entities.SaveChanges();
                        outputs = "Inserted";
                    }
                }
                catch (DbEntityValidationException ex)
                {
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
        ///http://localhost:4095/api/customer/UpdateCustomerSatisfactionGroup
        public string UpdateCustomerSatisfactionGroup(List<CustomerSatisfactionGroupViewModel> Custom)
        {
            Int32 Id = Convert.ToInt32(Custom[0].Id);
            Int32 QuestionId = Convert.ToInt32(Custom[0].QuestionId);
            string outputs = "";
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                try
                {
                    var entity = new CustomerSatisfactionGroup();
                    if (Id == 0)
                    {  //Insert                            

                        //var entit = entities.CustomerSatisfactionGroups.FirstOrDefault(f => f.QuestionId == QuestionId);
                        //if (entit != null)
                        //{                            
                        //    entities.CustomerSatisfactionGroups.Attach(entit);
                        //    entities.CustomerSatisfactionGroups.Remove(entit);
                        //    entities.SaveChanges();
                        //}

                        entity.GroupId = Custom.First().GroupId;
                        entity.QuestionId = Custom.First().QuestionId;
                        entity.ChangeDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
                        entity.ChangedBy = Custom[0].ChangedBy;
                        entities.CustomerSatisfactionGroups.Add(entity);
                        entities.SaveChanges();
                        outputs = "Inserted";
                    }
                    else  //Update
                    {
                        //var entit1 = entities.CustomerSatisfactionGroups.FirstOrDefault(f => f.QuestionId == QuestionId);
                        //if (entit1 != null)
                        //{
                        //    entities.CustomerSatisfactionGroups.Attach(entit1);
                        //    entities.CustomerSatisfactionGroups.Remove(entit1);
                        //    entities.SaveChanges();
                        //}

                        var entit = entities.CustomerSatisfactionGroups.FirstOrDefault(f => f.Id == Id);
                        entit.GroupId = Custom.First().GroupId;
                        entit.QuestionId = Custom.First().QuestionId;
                        entit.ChangeDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
                        entit.ChangedBy = Custom[0].ChangedBy;
                        entities.SaveChanges();
                        outputs = "Updated";
                    }
                }
                catch (DbEntityValidationException ex)
                {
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
        ///http://localhost:4095/api/customer/InsertCustomer
        public string InsertCustomer(List<CustomerViewModel> Custom)
        {
            Int64 cusId = Convert.ToInt64(Custom.First().CustomerId);
            string outputs = "";
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                try
                {
                    var entity = new Customer();
                    if (!string.IsNullOrEmpty(Custom.First().ExternalUserId))
                    {
                        var entit = entities.Customers.FirstOrDefault(f => f.CustomerId == cusId);
                        if (entit == null)
                        {  //Insert
                            if (Custom.First().RealLegalId == 2 | Custom.First().RealLegalId == 3)  ///حقوقی
                            {
                                entity.CustomerId = Custom.First().CustomerId;
                                entity.Name = Custom.First().Name;
                                entity.RegNumber = Custom.First().RegNumber;
                                entity.StockRegNumber = Custom[0].StockRegNumber;
                                entity.EconomicCode = Custom.First().EconomicCode;
                                if (Custom.First().CustomerTypeId == 0)
                                    entity.CustomerTypeId = 1;
                                else
                                    entity.CustomerTypeId = Custom.First().CustomerTypeId;
                                entity.FundTypeId = Custom[0].FundTypeId;
                                entity.RealLegalId = Custom.First().RealLegalId;
                                entity.RegLocation = Custom.First().RegLocation;
                                entity.StabDate = Custom.First().StabDate;
                                entity.CreationDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
                                entity.ExternalUserId = Custom.First().ExternalUserId;
                            }
                            else
                            {
                                entity.CustomerId = Custom.First().CustomerId;
                                entity.Name = Custom.First().Name;
                                entity.LastName = Custom.First().LastName;
                                if (Custom.First().CustomerTypeId == 0)
                                    entity.CustomerTypeId = 1;
                                else
                                    entity.CustomerTypeId = Custom.First().CustomerTypeId;
                                entity.RealLegalId = Custom.First().RealLegalId;
                                entity.CreationDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
                                entity.ExternalUserId = Custom.First().ExternalUserId;
                                entity.BirthDate = Custom.First().BirthDate;
                                entity.Gender = Custom.First().Gender;
                            }
                            entities.Customers.Add(entity);
                            entities.SaveChanges();
                            outputs = "Inserted";
                        }
                        else  //Update
                        {
                            if (Custom.First().RealLegalId == 2 | Custom.First().RealLegalId == 3)  ///حقوقی
                            {
                                entit.CustomerId = Custom.First().CustomerId;
                                entit.Name = Custom.First().Name;
                                entit.RegNumber = Custom.First().RegNumber;
                                entit.StockRegNumber = Custom[0].StockRegNumber;
                                entit.EconomicCode = Custom.First().EconomicCode;
                                if (Custom.First().CustomerTypeId == 0)
                                    entit.CustomerTypeId = 1;
                                else
                                    entit.CustomerTypeId = Custom.First().CustomerTypeId;
                                entit.FundTypeId = Custom[0].FundTypeId;
                                entit.RealLegalId = Custom.First().RealLegalId;
                                entit.RegLocation = Custom.First().RegLocation;
                                entit.StabDate = Custom.First().StabDate;
                                entit.CreationDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
                                entit.ExternalUserId = Custom.First().ExternalUserId;
                            }
                            else
                            {
                                entit.CustomerId = Custom.First().CustomerId;
                                entit.Name = Custom.First().Name;
                                entit.LastName = Custom.First().LastName;
                                if (Custom.First().CustomerTypeId == 0)
                                    entit.CustomerTypeId = 1;
                                else
                                    entit.CustomerTypeId = Custom.First().CustomerTypeId;
                                entit.RealLegalId = Custom.First().RealLegalId;
                                entit.CreationDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
                                entit.ExternalUserId = Custom.First().ExternalUserId;
                                entit.BirthDate = Custom.First().BirthDate;
                                entit.Gender = Custom.First().Gender;
                            }                            
                            entities.SaveChanges();
                            outputs = "Inserted";
                        }
                    }
                    else
                    {
                        entity.CustomerId = Custom.First().CustomerId;
                        entity.Name = Custom.First().Name;                        
                        entity.LastName = Custom.First().LastName;
                        entity.RegNumber = Custom.First().RegNumber;
                        entity.StockRegNumber = Custom.First().StockRegNumber;
                        entity.EconomicCode = (Custom.First().RealLegalId == 1 | Custom.First().RealLegalId == 3) ? "" : Custom.First().EconomicCode;
                        if (Custom.First().CustomerTypeId == 0)
                            entity.CustomerTypeId = 1;
                        else
                            entity.CustomerTypeId = Custom.First().CustomerTypeId;
                        entity.FundTypeId = Custom[0].FundTypeId;
                        entity.RealLegalId = Custom.First().RealLegalId;
                        entity.RegLocation = Custom.First().RegLocation;
                        entity.StabDate = Custom.First().StabDate;
                        entity.StaffNo = Custom.First().StaffNo;                        
                        entity.CEOName = Custom.First().CEOName;                        
                        entity.MainActDescr = Custom.First().MainActDescr;
                        entity.IndustryAct = Custom.First().IndustryAct;
                        entity.CreationDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
                        entity.ExternalUserId = Custom.First().ExternalUserId;
                        entity.IndustryTypeId = Custom.First().IndustryTypeId;                        
                        entity.BirthDate = Custom.First().BirthDate;                        
                        entity.Gender = Custom.First().Gender;
                        entities.Customers.Add(entity);
                        entities.SaveChanges();
                        outputs = "Inserted";
                    }                                                          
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
            //if (!ModelState.IsValid)
            //{
            //    return "Error in input data";
            //}
            //Custom = Custom.Where(x => x.CustomerId == Custom.First().CustomerId).ToList();
            
            string outputs = "";            
            var nif = Custom.First().CustomerId;
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                try
                {
                    var entity = entities.Customers.FirstOrDefault(f => f.CustomerId == nif);
                    if (entity != null)
                    {
                        if (entity.CustomerId != Custom.First().CustomerId)
                            outputs = "duplicate";
                        else
                        {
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
                            entity.CreationDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
                            entities.SaveChanges();
                            outputs = "Updated";
                        }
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
                    
                    entity.CustomerId = Custom.First().CustomerId;
                                        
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
        public string DestroyCustomerSatisfactionGroup(List<CustomerSatisfactionGroupViewModel> Custom)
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
                    var entity = new CustomerSatisfactionGroup();

                    entity.Id = Custom.First().Id;

                    entities.CustomerSatisfactionGroups.Attach(entity);
                    entities.CustomerSatisfactionGroups.Remove(entity);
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
        public string DestroyRequestNote(List<CustomerRequestSaleNoteViewModel> Custom)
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
                    var entity = new CustomerRequestSaleNote();

                    entity.Id = Custom.First().Id;

                    entities.CustomerRequestSaleNotes.Attach(entity);
                    entities.CustomerRequestSaleNotes.Remove(entity);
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
        public string InsertCustomerRequestForLegalAndFeas(List<CustomerRequestViewModel> CustomerRequest)
        {            
            string output = "";
            try
            {
                using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
                {
                    var entity = new CustomerRequest();
                    entity.CustomerId = CustomerRequest[0].CustomerId;
                    entity.RequestStatus = "1";  ///در دست بررسی
                    entity.RequestSubjectId = 2;
                    entity.CreationDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));

                    entities.CustomerRequests.Add(entity);
                    entities.SaveChanges();
                    output = "Inserted";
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
        public string InsertCustomerRequestByExtUser(List<CustomerRequestViewModel> id)
        {            
            string output = "";
            try
            {
                using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
                {
                    var entity = new CustomerRequest();
                    entity.CustomerId = id[0].CustomerId;
                    entity.CreationDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR")); //id[0].CreationDate;
                    entity.RequestSubjectId = id[0].RequestSubjectId;
                    entity.RequestTypeId = id[0].RequestTypeId;
                    entity.ContractSAMTImportExportTypeId = id[0].ContractSAMTImportExportTypeId;
                    entity.StaffNoForRequest = id[0].StaffNoForRequest;
                    entity.TurnOverForRequest = id[0].TurnOverForRequest;
                    entity.ApplicantName = id[0].ApplicantName;
                    entity.ApplicantMobile = id[0].ApplicantMobile;
                    entity.RequestStatus = "1"; ///by default: در دست بررسی
                    entity.RequestStatusDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
                    entity.RequestStatusBy = "system";
                    entity.IndustryTypeId = id[0].IndustryTypeId;
                    entity.MainActDescr = id[0].MainActDescr;
                    entity.RankingDeterminSugFee = id[0].RankingDeterminSugFee;
                    entity.ContractSugFee = id[0].ContractSugFee;
                    entity.FinancialStatementYear = id[0].FinancialStatementYear;
                    if (entity.RequestSubjectId == 6)  ///StockFunds
                    {
                        entity.StockFundMgrName = id[0].StockFundMgrName;
                        entity.StockFundMgrNatId = id[0].StockFundMgrNatId;
                        entity.StockFundMgrRegNo = id[0].StockFundMgrRegNo;
                        entity.WhoSignFundOrFundMgr = id[0].WhoSignFundOrFundMgr;
                    }
                    entities.CustomerRequests.Add(entity);
                    entities.SaveChanges();
                    output = "Inserted-" + Convert.ToString(entity.RequestId);

                    //////Sending SMS to Mr. Sadeghi
                    string msg = "";
                    if (id[0].RealLegalId == 1)
                    {
                        if (id[0].Gender == "آقا")
                            msg += "آقای ";
                        else if (id[0].Gender == "خانم")
                            msg += "خانم ";
                        msg += id[0].Name + " " + id[0].LastName + " با شماره ملی: " + id[0].CustomerId;
                    }
                    else
                    {
                        if (entity.RequestSubjectId == 6)
                        {
							if (!id[0].Name.Contains("صندوق"))
							{
								msg += "صندوق";
								msg += " " + id[0].Name;
							}
						}
                        else if (entity.RequestSubjectId == 8)
                        {
                            if (!id[0].Name.Contains("شرکت"))
                            {
                                msg += "شرکت";
                                msg += " " + id[0].Name;
                            }
                        }
                        else
                            msg += id[0].Name;
                        msg += " با شناسه ملی" + id[0].CustomerId;
                    }

                    string msg2 = msg + " بعنوان شخصیت متقاضی رتبه بندی توسط " + id[0].MobileNo + " در سایت برهان به ثبت رسید و تقاضای رتبه بندی ارسال نمود، جهت اطلاعات بیشتر به بخش 'درخواستهای مشتریان' و شماره درخواست:" + entity.RequestId + " " + "در سیستم کنترل قراردادها مراجعه کنید." + "\n" + DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR")) + "-" + DateTime.Now.ToString("HH:mm:ss") + "\nلغو 11";
                    Cls_SMS.ClsSend sms_Single = new Cls_SMS.ClsSend();
                    string[] ret1 = new string[2];
                    ///Send SMS to Sadeghi
                    string sadeghiCellPhone = "09123253200";
                    string sepahvandCellPhone = "09127799908";
                    //ret1 = sms_Single.SendSMS_Single(msg2, sadeghiCellPhone, "10000088730060", "web_borhan", "YGj3vq92MePSJMz", "http://193.104.22.14:2055/CPSMSService/Access", "BORHAN", false);
                    ///Send SMS to Customer
                    string msg3 = "درخواست رتبه بندی " + msg + " به شماره پیگیری: " + entity.RequestId + " " + "با موفقیت در شرکت رتبه بندی اعتباری برهان ثبت شد." + "\n" + "ضمن سپاس از شما، کارشناسان برهان در اسرع وقت با شما تماس خواهند گرفت." + "\n" + DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR")) + "-" + DateTime.Now.ToString("HH:mm:ss") + "\nلغو 11";
                    sms_Single.SendSMS_Single(msg3, id[0].MobileNo, "10000088730060", "web_borhan", "YGj3vq92MePSJMz", "http://193.104.22.14:2055/CPSMSService/Access", "BORHAN", false);
                }
            }
            catch (DbEntityValidationException ex)
            {
                output = ex.Message;
                Cls_SMS.ClsSend sms_Single = new Cls_SMS.ClsSend();
                string msg = ex.Message + "\n" + DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR")) + "-" + DateTime.Now.ToString("HH:mm:ss") + "\nلغو 11";
                sms_Single.SendSMS_Single(msg, "09127799908", "10000088730060", "web_borhan", "YGj3vq92MePSJMz", "http://193.104.22.14:2055/CPSMSService/Access", "BORHAN", false);
            }
            return output;
        }

		[AllowAnonymous]
		[Authorize(Roles = "Admin, Normal")]
		[HttpPost]
		public string InsertCustomerRequestAttach(List<CustomerRequestAttach> CustomerRequestAttach)
		{
			string outputs = "";
			using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
			{
				try
				{
                    int? reqId = CustomerRequestAttach[0].RequestId;
                    string type = CustomerRequestAttach[0].Type;
                    var entit = entities.CustomerRequestAttaches.FirstOrDefault(x => x.RequestId == reqId & x.Type == type);
                    if (entit == null)
                    {
                        entities.CustomerRequestAttaches.AddRange(CustomerRequestAttach);
                        entities.SaveChanges();
                        outputs = "Inserted";
                    }
                    else
                    {
                        entit.Path = CustomerRequestAttach[0].Path;
                        entit.name = CustomerRequestAttach[0].name;
                        entit.extension = CustomerRequestAttach[0].extension;
                        entit.size = CustomerRequestAttach[0].size;
                        entit.AttachDate = CustomerRequestAttach[0].AttachDate;
                        entities.SaveChanges();
                        outputs = "Inserted";
                    }
				}
				catch (DbEntityValidationException ex)
				{
					if (ex.InnerException.InnerException.Message.Contains("duplicate key"))
						outputs = "duplicate";
					else
						outputs = ex.Message;
				}
			}
			return outputs;
		}

		//[AllowAnonymous]
		//[Authorize(Roles = "Admin, Normal")]
		//[HttpPost]
		//public string UpdateCustomerRequestForAttach(List<CustomerRequest> id)
		//{
		//    string output = "";
		//    int? requestId = id[0].RequestId;
		//    try
		//    {
		//        using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
		//        {
		//            var entity = entities.CustomerRequests.FirstOrDefault(x => x.RequestId == requestId);
		//            if (entity != null)
		//            {
		//                entity.Path = id[0].Path;
		//                entity.FileName = id[0].FileName;
		//                entity.extension = id[0].extension;
		//                entity.size = id[0].size;
		//                entities.SaveChanges();
		//                output = "Updated";
		//            }                        
		//        }
		//    }
		//    catch (Exception ex)
		//    {
		//        output = ex.Message;
		//    }
		//    return output;
		//}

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
        public string UpdateCustomerRequestForRepEnterStaffSalary(List<CustomerRequestViewModel> Custom)
        {
            int requestId = Custom[0].RequestId;
            string output = "";            
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var entity = entities.CustomerRequests.FirstOrDefault(x => x.RequestId == requestId);
                if (entity != null)
                {
                    entity.RepEnterStaffSalary = Custom[0].RepEnterStaffSalary;
                    entities.SaveChanges();
                    output = "Updated";
                }
            }
            return output;
        }

        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpPost]
        public string UpdateCustomerForNewRep(List<CustomerViewModel> Custom)
        {
            long customerId = Custom[0].CustomerId;
            string output = "";
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var entity = entities.Customers.FirstOrDefault(x => x.CustomerId == customerId);
                if (entity != null)
                {
                    entity.ExternalUserId = Custom[0].ExternalUserId;
                    entities.SaveChanges();
                    output = "Updated";
                }
            }
            return output;
        }

        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpPost]
        public string UpdateCustomerRequestForNewRep(List<CustomerRequestViewModel> Custom)
        {
            long customerId = Custom[0].CustomerId;
            string output = "";
            using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var entity = entities.CustomerRequests.Where(x => x.CustomerId == customerId).ToList();
                foreach (var item in entity)
                {
                    item.ApplicantName = Custom[0].ApplicantName;
                    item.ApplicantMobile = Custom[0].ApplicantMobile;
                    entities.SaveChanges();
                    output = "Updated";
                }
            }
            return output;
        }

		[AllowAnonymous]
		[Authorize(Roles = "Admin, Normal")]
		[HttpPost]
		public string UpdateCustomerRequestForLoanFee(List<CustomerRequestViewModel> Custom)
		{
			int RequestId = Custom[0].RequestId;
			string output = "";
			using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
			{
                var entity = entities.CustomerRequests.FirstOrDefault(x => x.RequestId == RequestId);
                if (entity != null & Custom[0].ContractSugFee != null & Custom[0].ContractSugFee != 0)
                {
                    entity.ContractSugFee = Custom[0].ContractSugFee;
                    entity.RankingDeterminSugFee = Custom[0].ContractSugFee;
                    entity.Discount = Custom[0].Discount;
                    entities.SaveChanges();
                    output = "Updated";
                }
			}
			return output;
		}

		[AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpPost]
        public string UpdateContactForNewRep(List<ContactViewModel> Contact)
        {
            long customerId = Contact[0].CustomerId;
            string output = "";

            string oldMobileWithZero = "", oldMobileWithoutZero = "";
            var one = Contact[0].RepOldMobileNo.Substring(0, 1);
            var two = Contact[0].RepOldMobileNo.Substring(0, 2);
            if (one == "9")
            {
                oldMobileWithZero = "0" + Contact[0].RepOldMobileNo;
                oldMobileWithoutZero = Contact[0].RepOldMobileNo;
            }

            if (two == "09")
            {
                oldMobileWithZero = Contact[0].RepOldMobileNo;
                oldMobileWithoutZero = Contact[0].RepOldMobileNo.Substring(1, Contact[0].RepOldMobileNo.Length - 1);
            }

                using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
            {
                var entity = entities.Contacts.Where(x => x.CustomerId == customerId).ToList();
                foreach (var item in entity)
                {
                    if (item.RepMobileNo == oldMobileWithZero | item.RepMobileNo == oldMobileWithoutZero)
                    {
                        item.Represent = Contact[0].Represent;
                        item.RepMobileNo = Contact[0].RepMobileNo;
                        entities.SaveChanges();
                        output = "Updated";
                    }
                }
            }
            return output;
        }

        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpPost]
        public string UpdateCustomerRequest(List<string> id)
        {
            Int64 customerId = Convert.ToInt64(id[0]);
            int requestId = Convert.ToInt32(id[1]);
            string sendByWho = id[2];
            string status = id[3];
            string dscr = id[4];
            int source = Convert.ToInt32(id[5]);
            string insVer = "";
            string insDate = "";
             
            if (id.Count >= 7)
            {
                insVer = id[6];
                insDate = id[7];
            }
            string output = "";
            try
            {
                using (BCR_CustomerEnt entities = new BCR_CustomerEnt())
                {
                    var entity = entities.CustomerRequests.FirstOrDefault(x => x.CustomerId == customerId & x.RequestId == requestId);  
                    if (entity != null)
                    {

                        /////////////////////////////////////Interest Confilict/////////////////////////                        
                        if (sendByWho == "MatchManager")
                        {
                            entity.InterestStatus = status;
                            entity.MatchManagerReportToCeoDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
                            entity.MatchManagerReportDescription = dscr;
                            entity.HaveInstructionTypeId = source;
                            entity.InstructionVersion = insVer;
                            entity.InstructionDate = insDate;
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
                            entity.HaveTimeAndSourceTypeId = source;                            
                        }
                        else if (sendByWho == "CEOFeas")
                        {
                            int ceoStatus = Convert.ToInt32(id[5]);
                            int ceoDecision = Convert.ToInt32(id[6]);
                            if (ceoStatus != 0)
                            {
                                if (string.IsNullOrEmpty(id[15]))
                                {
                                    if (id[5] != "")
                                        entity.CEOFeasStatusDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
                                }
                                else
                                    entity.CEOFeasStatusDate = id[15];
                            }
                            entity.CEOFeasDescription = dscr;
                            entity.CEOFeasStatusTypeId = ceoStatus;
                            entity.CEOFeasDecisionTypeId = ceoDecision;
                            if (ceoDecision != 0)
                            {
                                if (string.IsNullOrEmpty(id[16]))
                                {
                                    if (id[6] != "")
                                        entity.CEOFeasDecisionDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
                                }
                                else
                                    entity.CEOFeasDecisionDate = id[16];
                            }
                            entity.TotalSalary = (id[7]=="") ? 0: Convert.ToInt64(id[7]);
                            entity.ProfitPercent = (id[8] == "") ? 0 : Convert.ToInt32(id[8]);
                            entity.OverloadPercent = (id[9] == "") ? 0 : Convert.ToInt32(id[9]);
                            entity.TotalCost = (id[10] == "") ? 0 : Convert.ToInt64(id[10]);
                            entity.RankingDeterminSugFee = (id[11] == "") ? 0 : Convert.ToInt64(id[11]);
                            entity.RankMonitoringSugFee = (id[12] == "") ? 0 : Convert.ToInt64(id[12]);
                            entity.StockRankingSugFee = (id[13] == "") ? 0 : Convert.ToInt64(id[13]);
                            entity.ContractSugFee = (id[14] == "") ? 0 : Convert.ToInt64(id[14]);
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
                        ent.HaveTimeAndSourceTypeId = source;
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
