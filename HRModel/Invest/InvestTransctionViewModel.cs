using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace HRModel
{

    public class CompSecurityDataViewModel
    {
        public int CompSecData_Pk { get; set; }
        public string CompanyName { get; set; }
        public string TradingSymbol_BSE { get; set; }
        public string TradingSymbol_NSE { get; set; }
        public string TradingSymbol_FO { get; set; }
        public string SecurityType { get; set; }
        public string ISIN { get; set; }
        [Display(Name = "Script Code")]
        public string Script_Code { get; set; }

        public int? UpdateBy { get; set; }
        public DateTime? UpdateOn { get; set; }
        public string IPAddress { get; set; }
        public int SecurityTypeId { get; set; }
        public List<CompSecurityDataViewModel> CompanyList { get; set; } = new List<CompSecurityDataViewModel>();

    }


    public class InvestTransactionViewModel
    {
        public int TransactionId_Pk { get; set; }

        // Change from int? to int with default value 0
        public int? AssetMgmtCompId_fk { get; set; }
        public int? AcctClientId_fk { get; set; }
        public int? Company { get; set; }

        public string AssetMgmtCompany { get; set; }
        public string AccountClient { get; set; }
        public string CompanyName { get; set; }

        public string SecurityType { get; set; }
        public string Exchange { get; set; }
        [Display(Name = "Trade Date")]
        public DateTime? TradeDate { get; set; }
        [Display(Name = "Trade Type")]
        public string TradeType { get; set; }
        [Display(Name = "Expiry Date")]
        public DateTime? ExpiryDate { get; set; }
        [Display(Name = "Strike Price")]
        public decimal? StrikePrice { get; set; }
        [Display(Name = "Option Type")]
        public string OptionType { get; set; }
        [Display(Name = "Trade Qty")]
        public decimal? TradeQty { get; set; }
        public decimal? Price { get; set; }
        [Display(Name = "Total Value")]
        public decimal? TotalValue { get; set; }
        [Display(Name = "Order No")]
        public string OrderNo { get; set; }
        [Display(Name = "Trade Time")]
        [DisplayFormat(DataFormatString = "{0:HH:mm}", ApplyFormatInEditMode = true)]
        public DateTime? TradeTime { get; set; }
        [Display(Name = "TradeNo")]
        public string TradeNo { get; set; }
        public decimal? Brokerage { get; set; }
        [Display(Name = "Transaction Charges")]
        public decimal? TransactionCharges { get; set; }
        public decimal? GST { get; set; }
        [Display(Name = "Stamp Duty")]
        public decimal? StampDuty { get; set; }
        [Display(Name = "IPFT Charges")]
        public decimal? IPFTCharges { get; set; }
        public decimal? STT { get; set; }
        [Display(Name = "Sebi Charges")]
        public decimal? SebiCharges { get; set; }
        public string UpdateBy { get; set; }
        public DateTime? UpdateOn { get; set; }
        public string IPAddress { get; set; }
        public string AssetMgmtCompName { get; set; }
        public string AccountClientName { get; set; }

        public List<InvestTransactionViewModel> TransactionList { get; set; } = new List<InvestTransactionViewModel>();
    }

    public class ClientAccountDetailModel
    {
        public int AcctClientId_Pk { get; set; }

        public int? AssetMgmtCompId { get; set; }
        public string AssetMgmtCompName { get; set; }
        public string Account_ClientId { get; set; }
        public string FolioNo_AccountCode { get; set; }
        public string AccountHolder { get; set; }
        public string AccountManagerName { get; set; }
        public string Comment { get; set; }
        public int? AssetMgmtSubCompid_fk { get; set; }
        public List<ClientAccountDetailModel> AccountList { get; set; }
    }

    // Invest Security type
    public class InvestSecurityTypeModel
    {
        public int InvestSecurityTypeId_Pk { get; set; }

        [Required(ErrorMessage = "Security Type (Full) is required")]
        public string SecurityTypeFull { get; set; }

        [Required(ErrorMessage = "Security Type (Short) is required")]
        public string SecurityTypeShort { get; set; }

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; }
        public List<InvestSecurityTypeModel> InvestCompanyList { get; set; }

    }

    //Investment type
    public class InvestmentTypeModel
    {
        public int InvestTypeId_Pk { get; set; }

        [Required(ErrorMessage = "Investment Type is required")]
        public string InvestmentType { get; set; }

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; }
        public List<InvestmentTypeModel> InvestmentList { get; set; }

    }

    //Asset managemnet Sub Comapany
    public class AssetMgmtSubCompVM
    {
        public int AssetMgmtSubCompid_Pk { get; set; }

        [Required(ErrorMessage = "Asset Management Sub Company is required")]
        public string CompName { get; set; }

        public string CompAdd { get; set; }

        [EmailAddress]
        public string CompEmailId { get; set; }

        //Existing + Active Contact
        public List<AssetMgmtSubCompContactVM> Contacts { get; set; }
        public List<AssetMgmtSubCompVM> SubCompanyList { get; set; }

		//History Removed Contacts
		public List<AssetMgmtSubCompContactHistoryVM> ContactHistory { get; set; }

	}
    //Asset managemnet Sub Comapany Contact
    public class AssetMgmtSubCompContactVM
	{
		public int AssetMgmtSubCompContactid_Pk { get; set; }
		public string ContactPerson { get; set; }
		public string ContactDesignation { get; set; }
		public string ContactMobile { get; set; }
	}



	public class AssetMgmtSubCompContactHistoryVM
	{
		public string CompName { get; set; }
		public string CompAdd { get; set; }
		public string CompEmailId { get; set; }

		public string ContactPerson { get; set; }
		public string ContactDesignation { get; set; }
		public string ContactMobile { get; set; }

		public string ActionType { get; set; }
		public int? UpdateBy { get; set; }
		public DateTime? UpdateOn { get; set; }
	}


}


