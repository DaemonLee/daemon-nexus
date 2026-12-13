namespace DaemonNexus;

public static class DaemonNexusDomainErrorCodes
{
    // Core
    public const string CompanyNameAlreadyExists = "DaemonNexus:00001";
    public const string BranchCodeAlreadyExists = "DaemonNexus:00002";
    public const string CompanyCurrencyLocked = "DaemonNexus:00003";
    public const string CompanyRestrictionBlocked = "DaemonNexus:00004";
    public const string DuplicateRecord = "DaemonNexus:00005";
    public const string DocumentSeriesNotConfigured = "DaemonNexus:18003";
    public const string DocumentNumberGenerationFailed = "DaemonNexus:18004";
    public const string BomReplaceSameBom = "DaemonNexus:18005";
    public const string BomReplaceItemMismatch = "DaemonNexus:18006";
    public const string ItemNotFound = "DaemonNexus:ItemNotFound";
    public const string ExceedsActualQty = "DaemonNexus:ExceedsActualQty";

    // Cross-Cutting
    public const string PrintFormatNotFound = "DaemonNexus:PrintFormatNotFound";
    public const string EntityNotFound = "DaemonNexus:00006";
    public const string DocumentNotEditable = "DaemonNexus:00007";
    public const string ValidationFailed = "DaemonNexus:00008";
    public const string DateRangeInvalid = "DaemonNexus:00011";

    // Document Workflow
    public const string InvalidStatusTransition = "DaemonNexus:01001";

    // Accounting
    public const string UnbalancedJournalEntry = "DaemonNexus:02001";
    public const string FiscalYearClosed = "DaemonNexus:02002";
    public const string AccountIsGroup = "DaemonNexus:02003";
    public const string PaymentTermsPortionMustBe100 = "DaemonNexus:02004";
    public const string InvoiceAlreadySettled = "DaemonNexus:02010";
    public const string PartyNotAllowedOnAccount = "DaemonNexus:02012";
    public const string DuplicateReversalDraft = "DaemonNexus:02063"; // was DaemonNexus:02013 (collided with AccountCannotBeDeleted)
    public const string InvalidBankRuleRegexPattern = "DaemonNexus:02064"; // was hardcoded "DaemonNexus:02013" (collided with AccountCannotBeDeleted)
    public const string DefaultAccountNotConfigured = "DaemonNexus:02065"; // was hardcoded "DaemonNexus:02001" (collided with UnbalancedJournalEntry)
    public const string StockEntryGlPurposeNotSupported = "DaemonNexus:02084";

    // Tax
    public const string NoApplicableTaxRule = "DaemonNexus:03001";
    public const string CreditLimitExceeded = "DaemonNexus:03002";
    public const string ShippingRuleAccountCompanyMismatch = "DaemonNexus:03007";

    // E-Invoice
    public const string EInvoiceSubmissionFailed = "DaemonNexus:04001";
    public const string LhdnCancellationWindowExpired = "DaemonNexus:04002";
    public const string EInvoiceCancellationFailed = "DaemonNexus:04003";
    public const string CannotCancelInvoiceWithValidEInvoice = "DaemonNexus:04040";
    public const string LinkedPurchaseOrderClosed = "DaemonNexus:04041";
    public const string LinkedSubcontractingOrderClosed = "DaemonNexus:04042";
    public const string SupplierOnHold = "DaemonNexus:04004";
    public const string BelowMinimumOrderQty = "DaemonNexus:04005";

    // Import/Export
    public const string UnsupportedEntityType = "DaemonNexus:05001";

    // Approval Workflow
    public const string ApprovalPending = "DaemonNexus:06005"; // was DaemonNexus:06001 (collided with AssetCompanyMismatch)
    public const string ApprovalAlreadyReviewed = "DaemonNexus:06006"; // was DaemonNexus:06002 (collided with AssetCannotBeMoved)

    // Document Conversion
    public const string DocumentMustBeSubmittedForConversion = "DaemonNexus:07007"; // was DaemonNexus:07001 (collided with DuplicatePayrollEntry)
    public const string DocumentAlreadyConverted = "DaemonNexus:07002";
    public const string QuotationExpired = "DaemonNexus:07003";
    public const string DeliveryNoteCustomerMismatch = "DaemonNexus:07004";
    public const string ProjectCustomerMismatch = "DaemonNexus:07006";

    // Manufacturing
    public const string PlannedEndDateBeforeStartDate = "DaemonNexus:10001";
    public const string ActualEndDateBeforeStartDate = "DaemonNexus:10002";
    public const string MaterialRequestAlreadyExists = "DaemonNexus:10003";
    public const string ProductionPlanHasNoItems = "DaemonNexus:10004";
    public const string ProductionPlanWorkOrdersAlreadyGenerated = "DaemonNexus:10005";

    // Inventory
    public const string InsufficientStock = "DaemonNexus:05002";
    public const string QualityInspectionHasNoReadings = "DaemonNexus:05003";
    public const string LandedCostHasNoItems = "DaemonNexus:05004";
    public const string LandedCostHasNoCharges = "DaemonNexus:05005";
    public const string LandedCostDistributionMismatch = "DaemonNexus:05006";
    public const string StockFrozenPeriod = "DaemonNexus:05007";
    public const string AccountingPeriodClosed = "DaemonNexus:05008";

    // Budget
    public const string BudgetHasNoAccounts = "DaemonNexus:02005";
    public const string BudgetLevel1RequiresLevel2 = "DaemonNexus:02006";
    public const string BudgetLevel2RequiresLevel3 = "DaemonNexus:02007";
    public const string BudgetExceeded = "DaemonNexus:02008";
    public const string OverAllocation = "DaemonNexus:02009";

    // Quality Inspection
    public const string QualityInspectionRequired = "DaemonNexus:05009";
    public const string QualityInspectionRejected = "DaemonNexus:05010";
    public const string QualityInspectionNotAllowedAfterSubmission = "DaemonNexus:05068";
    public const string QualityInspectionNotRequired = "DaemonNexus:05069";
    public const string PutawayRuleDuplicate = "DaemonNexus:05070";
    public const string PutawayRuleWarehouseCompanyMismatch = "DaemonNexus:05071";
    public const string PutawayRuleCapacityBelowStock = "DaemonNexus:05072";
    public const string PutawayRulePriorityInvalid = "DaemonNexus:05073";
    public const string QualityInspectionInvalidFormula = "DaemonNexus:05074";
    public const string StockReconciliationActiveReservation = "DaemonNexus:05075";

    // Batch/Serial
    public const string BatchExpired = "DaemonNexus:05011";
    public const string BatchDisabled = "DaemonNexus:05012";
    public const string SerialNoNotFound = "DaemonNexus:05064";
    public const string SerialNoNotActive = "DaemonNexus:05065";
    public const string SerialNoWarehouseMismatch = "DaemonNexus:05066";
    public const string SerialNoDuplicate = "DaemonNexus:05067";
    public const string GroupWarehouseCannotReceiveStock = "DaemonNexus:05014";
    public const string ValuationMethodChangeLocked = "DaemonNexus:05015";
    public const string MissingWarehouse = "DaemonNexus:05016";
    public const string SameWarehouseTransfer = "DaemonNexus:05063"; // was hardcoded "DaemonNexus:05017" (collided with raw-string ItemAppService "cannot deactivate item" throws)
    public const string CannotDeleteItem = "DaemonNexus:05018";

    // Barcode Scanner
    public const string BarcodeRequired = "DaemonNexus:05061";
    public const string InsufficientRawMaterial = "DaemonNexus:10008";
    public const string CannotDeleteBOM = "DaemonNexus:10009";
    public const string BomNotFound = "DaemonNexus:10034";

    // Pricing Rule
    public const string PricingRuleAmbiguity = "DaemonNexus:11002";

    // Inter-Company
    public const string InterCompanyPartyMismatch = "DaemonNexus:09001";
    public const string InterCompanyInvoiceAlreadyCreated = "DaemonNexus:09002";
    public const string InterCompanyRateMismatch = "DaemonNexus:09003";
    public const string InterCompanyPriceListMustBeBuyingAndSelling = "DaemonNexus:09004";

    // Returns
    public const string ReturnQtyMustBeNegative = "DaemonNexus:08001";
    public const string ReturnMustReferenceOriginal = "DaemonNexus:08002";
    public const string ReturnExchangeRateMismatch = "DaemonNexus:08003";
    public const string ReturnQtyExceedsOriginal = "DaemonNexus:08004";

    // Over-delivery/receipt/billing
    public const string OverDelivery = "DaemonNexus:08005";
    public const string OverReceipt = "DaemonNexus:08006";
    public const string OverBilling = "DaemonNexus:08007";
    public const string CannotSellFromSampleRetentionWarehouse = "DaemonNexus:08013";
    public const string CannotConsumeFromSampleRetentionWarehouse = "DaemonNexus:08017";
    public const string ReturnPartyMismatch = "DaemonNexus:08014";
    public const string OverTransfer = "DaemonNexus:08010";

    // Document Guards
    public const string CannotCancelWithPayments = "DaemonNexus:01002";
    public const string FuturePostingDate = "DaemonNexus:01003";
    public const string BaseCurrencyExchangeRateMustBeOne = "DaemonNexus:01004";
    public const string InvalidExchangeRate = "DaemonNexus:01005";
    public const string PaymentEntryUsedInReconciliation = "DaemonNexus:01009";
    public const string CannotCancelWithSubmittedDependents = "DaemonNexus:01010";
    public const string InvalidDateRange = "DaemonNexus:01011";
    public const string PriorFiscalYearNotClosed = "DaemonNexus:02011";

    // Item Validation
    public const string ItemInactive = "DaemonNexus:05013";

    // Opening Invoice
    public const string OpeningInvoiceCannotUpdateStock = "DaemonNexus:01006";

    // Input Validation
    public const string DocumentMustHaveItems = "DaemonNexus:01007";
    public const string AmountMustBePositive = "DaemonNexus:01008";

    // Payment Entry
    public const string DuplicatePaymentReference = "DaemonNexus:02021";

    // Manufacturing
    public const string WorkOrderOverproduction = "DaemonNexus:10006";
    public const string BomCycleDetected = "DaemonNexus:10007";
    public const string ProductionPlanQuantityExceeded = "DaemonNexus:10032";
    public const string OperationsNotComplete = "DaemonNexus:10033";

    // Projects
    public const string CircularDependencyDetected = "DaemonNexus:13001";
    public const string DependenciesIncomplete = "DaemonNexus:13002";

    // Subscription
    public const string SubscriptionNotActive = "DaemonNexus:12001";
    public const string SubscriptionHasNoPlans = "DaemonNexus:12002";

    // HR
    public const string InsufficientLeaveBalance = "DaemonNexus:14001";
    public const string CannotDeleteUsedAllocation = "DaemonNexus:14002";
    public const string LeaveOverlap = "DaemonNexus:14004";

    // Supplier Scorecard
    public const string ScorecardBlockedPO = "DaemonNexus:04006";
    public const string ScorecardBlockedRFQ = "DaemonNexus:04007";
    public const string CannotDeleteCustomer = "DaemonNexus:03003";
    public const string CustomerNameCannotMatchCustomerGroup = "DaemonNexus:03004";
    public const string CannotDeleteSupplier = "DaemonNexus:04008";
    public const string DuplicateSupplierInvoice = "DaemonNexus:04009";
    public const string DuplicateRfqSupplier = "DaemonNexus:04010";
    public const string SupplierNameCannotMatchSupplierGroup = "DaemonNexus:04030";
    public const string ScorecardCriteriaWeightMustBe100 = "DaemonNexus:04031"; // was hardcoded "DaemonNexus:04009" (collided with DuplicateSupplierInvoice)
    public const string ScorecardStandingRangeInvalid = "DaemonNexus:04032"; // was hardcoded "DaemonNexus:04010" (collided with DuplicateRfqSupplier)
    public const string PurchaseOrderItemNotFoundForDelivery = "DaemonNexus:04033"; // was hardcoded "DaemonNexus:04016" (collided with DropShipItemNotFound)
    public const string MaterialRequestItemNotFound = "DaemonNexus:04034"; // was hardcoded "DaemonNexus:04016" (collided with DropShipItemNotFound)
    public const string DuplicateMaterialRequestItemSelection = "DaemonNexus:04035"; // was hardcoded "DaemonNexus:04019" (collided with UpdateItemsQtyBelowReceived)
    public const string QtyExceedsPendingMaterialRequest = "DaemonNexus:04036"; // was hardcoded "DaemonNexus:04020" (collided with UpdateItemsRateBelowBilled)
    public const string SupplierQuotationHasNoItems = "DaemonNexus:04037"; // was hardcoded "DaemonNexus:04017" (collided with DropShipQtyReductionExceeded)
    public const string PurchaseInvoiceOnHold = "DaemonNexus:04038";
    public const string ReleaseDateMustBeFuture = "DaemonNexus:04039";
    public const string CannotCombinePurchaseOrders = "DaemonNexus:04043";
    public const string DeliveryWarehouseNotReserved = "DaemonNexus:05058";
    public const string CaseNumberRangeOverlap = "DaemonNexus:05059";
    public const string DeliveryNoteNotFullyPacked = "DaemonNexus:05060";
    public const string UsedWorkOrderReservationCannotBeCancelled = "DaemonNexus:05103";
    public const string CannotCancelWithDraftDependents = "DaemonNexus:01019";
    public const string DuplicateCustomerPoNumber = "DaemonNexus:01020";
    public const string PartyCannotRepresentOwnCompany = "DaemonNexus:03005";
    public const string InternalPartyAlreadyExists = "DaemonNexus:03006";

    // Timesheet Billing
    public const string NoUnbilledTimesheetEntries = "DaemonNexus:15001";
    public const string AssetMissingRequiredField = "DaemonNexus:15002";
    public const string AssetDisposalAccountMissing = "DaemonNexus:15003";
    public const string LocationCannotBeDeleted = "DaemonNexus:15004"; // was hardcoded "DaemonNexus:15002" (collided with AssetMissingRequiredField)
    public const string AssetCategoryCannotBeDeleted = "DaemonNexus:15005"; // was hardcoded "DaemonNexus:15002" (collided with AssetMissingRequiredField)
    public const string TimesheetOverlappingTimeLog = "DaemonNexus:15006"; // was hardcoded "DaemonNexus:15002" (collided with AssetMissingRequiredField)
    public const string AssetShiftInsufficientUnassignedPeriods = "DaemonNexus:15007"; // was hardcoded "DaemonNexus:15003" (collided with AssetDisposalAccountMissing)
    public const string AssetValueAdjustmentAccountMissing = "DaemonNexus:15008";
    public const string AssetCapitalizationAccountMissing = "DaemonNexus:15009";
    public const string CannotCancelScheduleOfSubmittedAsset = "DaemonNexus:15010";

    // Accounting — Additional
    public const string AccountCannotBeDeleted = "DaemonNexus:02013";

    // Inventory — Additional
    public const string WarehouseCannotBeDeleted = "DaemonNexus:05019";

    // E-Invoice — Additional
    public const string EInvoiceValidationFailed = "DaemonNexus:EInvoice:00010";
    public const string EInvoiceConsolidationAtLeastTwoInvoices = "DaemonNexus:EInvoice:00011";
    public const string EInvoiceConsolidationNoValidInvoices = "DaemonNexus:EInvoice:00012";
    public const string EInvoiceConsolidationAlreadyConsolidated = "DaemonNexus:EInvoice:00013";
    public const string EInvoiceConsolidationB2BNotAllowed = "DaemonNexus:EInvoice:00014";
    public const string EInvoiceAllItemsExceedConsolidationThreshold = "DaemonNexus:EInvoice:00015";

    // Purchasing — Buying Controller Validations
    public const string PostingDateBeforePODate = "DaemonNexus:04011";
    public const string AssetExistsOnReturnDocument = "DaemonNexus:04012";
    public const string FromWarehouseEqualsTargetWarehouse = "DaemonNexus:04013";
    public const string FromWarehouseOnSubcontractedDocument = "DaemonNexus:04014";
    public const string ThreeWayMatchingFailed = "DaemonNexus:04015";
    public const string PurchaseOrderLinkRequired = "DaemonNexus:04028";
    public const string PurchaseReceiptLinkRequired = "DaemonNexus:04029";
    public const string DropShipItemNotFound = "DaemonNexus:04016";
    public const string DropShipQtyReductionExceeded = "DaemonNexus:04017";
    public const string DropShipQtyIncreaseExceeded = "DaemonNexus:04018";
    public const string UpdateItemsQtyBelowReceived = "DaemonNexus:04019";
    public const string UpdateItemsRateBelowBilled = "DaemonNexus:04020";

    // Subcontracting BOM
    public const string SubcontractingBomInvalidQty = "DaemonNexus:04021";
    public const string SubcontractingBomFinishedGoodDisabled = "DaemonNexus:04022";
    public const string SubcontractingBomFinishedGoodNotStockItem = "DaemonNexus:04023";
    public const string SubcontractingBomFinishedGoodNoDefaultBom = "DaemonNexus:04024";
    public const string SubcontractingBomServiceItemDisabled = "DaemonNexus:04025";
    public const string SubcontractingBomServiceItemIsStockItem = "DaemonNexus:04026";
    public const string SubcontractingBomFinishedGoodAlreadyActive = "DaemonNexus:04027";

    // Bank Transaction
    public const string BankTransactionCurrencyMismatch = "DaemonNexus:02022";
    public const string ExcludedFeeExceedsDeposit = "DaemonNexus:02023";
    public const string BidirectionalFeeTransaction = "DaemonNexus:02024";
    public const string IncludedFeeExceedsWithdrawal = "DaemonNexus:02025";

    // Selling Validations
    public const string SellingPriceBelowCost = "DaemonNexus:03015";

    // Accounting Dimensions
    public const string MandatoryDimensionMissing = "DaemonNexus:02026";
    public const string DimensionValueRestricted = "DaemonNexus:02027";

    // Chart of Accounts Import
    public const string ChartOfAccountsImportBlocked = "DaemonNexus:02028";
    public const string DuplicateAccountCode = "DaemonNexus:02029";

    // Opening Balance
    public const string OpeningBalanceOnlyBSAccounts = "DaemonNexus:02030";
    public const string OpeningBalanceGroupAccountBlocked = "DaemonNexus:02031";
    public const string OpeningBalanceNoTempAccount = "DaemonNexus:02032";
    public const string OpeningBalanceNoEntries = "DaemonNexus:02033";

    // Manufacturing — Extended
    public const string ItemHasVariants = "DaemonNexus:10010";
    public const string BomInactive = "DaemonNexus:10011";
    public const string WorkstationCapacityExceeded = "DaemonNexus:10012";
    public const string JobCardTimeLogRequired = "DaemonNexus:10031";

    // Sales — Extended
    public const string InstallationDateBeforeDelivery = "DaemonNexus:03016";
    public const string InstallationQtyExceedsDeliveryNote = "DaemonNexus:03039"; // was DaemonNexus:03032 (collided with TaxWithholdingCategoryNotFound), then DaemonNexus:03037 (collided with MaxDiscountExceeded)

    // Stock Entry — Extended
    public const string ExcessMaterialTransfer = "DaemonNexus:05030";

    // UOM
    public const string UomMustBeWholeNumber = "DaemonNexus:05029";

    // Inventory — Stock Closing
    public const string NoBalanceEntries = "DaemonNexus:05028";

    // Stock Reservation
    public const string InsufficientStockForReservation = "DaemonNexus:05031";

    // HR — Extended
    public const string AdvanceExceedsPayment = "DaemonNexus:14005";

    // Returns & Invoices — Extended
    public const string ReturnAccountMismatch = "DaemonNexus:08008";
    public const string ReturnWithStockZeroQty = "DaemonNexus:08009";
    public const string ReturnRateExceedsOriginal = "DaemonNexus:08011";
    public const string InvoiceOnHold = "DaemonNexus:08012";
    public const string ReturnItemNotFoundInOriginal = "DaemonNexus:08015";
    public const string ReturnBatchQtyExceedsDelivered = "DaemonNexus:08016";
    public const string ReturnSerialAlreadyReturned = "DaemonNexus:08018";
    public const string ReturnDuplicateSerialInDocument = "DaemonNexus:08019";
    public const string ReturnSerialNotFoundInOriginal = "DaemonNexus:08020";
    public const string ReturnConsolidatedPosNotAllowed = "DaemonNexus:08021";
    public const string ReturnSerialCustomerMismatch = "DaemonNexus:08022";

    // Payment Entry — Term Allocation
    public const string PaymentTermRequired = "DaemonNexus:02061"; // was DaemonNexus:02026 (collided with MandatoryDimensionMissing)
    public const string PaymentTermOutstandingExceeded = "DaemonNexus:02062"; // was DaemonNexus:02027 (collided with DimensionValueRestricted)

    // Serial and Batch Bundle
    public const string BundleQtyMismatch = "DaemonNexus:05032";

    // Item Standard Cost
    public const string StandardCostEffectiveDateInFuture = "DaemonNexus:05033";
    public const string StandardCostEffectiveDateBeforeLastSle = "DaemonNexus:05034";
    public const string StandardCostCannotCancel = "DaemonNexus:05035";

    // Repost Item Valuation
    public const string RepostAlreadyInProgress = "DaemonNexus:05036";

    // Transit Transfer
    public const string NoTransitWarehouseConfigured = "DaemonNexus:05037";
    public const string InvalidTransitSourceEntry = "DaemonNexus:05038";
    public const string TransitSourceNotPosted = "DaemonNexus:05039";
    public const string TransitReceivingEntryExists = "DaemonNexus:05040";

    // Repack / Disassemble
    public const string RepackMissingItems = "DaemonNexus:05041";
    public const string RepackMultiFgManualRate = "DaemonNexus:05042";
    public const string DisassembleSourceNotFound = "DaemonNexus:05043";
    public const string DisassembleCrossWorkOrder = "DaemonNexus:05044";
    public const string DisassembleQtyExceedsSource = "DaemonNexus:05045";
    public const string DisassembleScaleFactorMismatch = "DaemonNexus:05046";
    public const string StockReconciliationMissingExpenseAccount = "DaemonNexus:05047";
    public const string ManufactureMultiFgItemsNotAllowed = "DaemonNexus:05048";

    // Manufacturing
    public const string AllMaterialsAlreadyTransferred = "DaemonNexus:10013";
    public const string MaterialConsumptionDisabled = "DaemonNexus:10014";
    public const string DoubleConsumption = "DaemonNexus:10015";
    public const string ConsumedQtyExceedsTransferred = "DaemonNexus:10016";
    public const string BomFgCannotBeSecondaryItem = "DaemonNexus:10017";
    public const string InvalidProcessLossPercentage = "DaemonNexus:10018";
    public const string SecondaryItemCostAllocationInvalid = "DaemonNexus:10019";
    public const string PreviousOperationNotManufactured = "DaemonNexus:10020";
    public const string CompletionSplitMismatch = "DaemonNexus:10021";

    // Party Link
    public const string PartyCannotLinkToSelf = "DaemonNexus:00009";

    // Coupon Code
    public const string CouponCodeMaxUsageReached = "DaemonNexus:03017";
    public const string PricingRuleNotFound = "DaemonNexus:03040";
    public const string CouponCodeNotFound = "DaemonNexus:03041";
    public const string CouponCodeInvalid = "DaemonNexus:03042";

    // Overdue Billing
    public const string OverdueBillingThresholdExceeded = "DaemonNexus:03043";
    public const string LinkedSalesOrderClosed = "DaemonNexus:03044";
    public const string QtyExceedsPendingSalesOrder = "DaemonNexus:03045";

    // Lead
    public const string DuplicateLeadEmail = "DaemonNexus:03022";

    // Sales Partner / Commission
    public const string InvalidCommissionRate = "DaemonNexus:03023";

    // SO Update Items guards
    public const string SoItemQtyBelowDelivered = "DaemonNexus:03024";
    public const string SoItemRateBelowBilled = "DaemonNexus:03025";
    public const string SalesTeamPercentageMustTotal100 = "DaemonNexus:03026";

    // Bank Transaction — Auto-Reconcile
    public const string BankTransactionAlreadyReconciled = "DaemonNexus:02048";

    // Bank Clearance
    public const string ClearanceDateBeforePostingDate = "DaemonNexus:02049";
    public const string ClearanceDateBeforeChequeDate = "DaemonNexus:02095";
    public const string ExchangeRateMissing = "DaemonNexus:02096";
    public const string InvalidAccountMerge = "DaemonNexus:02097";

    // POS
    public const string NoPosOpeningEntry = "DaemonNexus:16003";
    public const string PosProfileAlreadyOpen = "DaemonNexus:16001";
    public const string PosUserAlreadyHasSession = "DaemonNexus:16002";
    public const string PosProfileHasOpenSession = "DaemonNexus:16004";
    public const string PosOpeningHasUnconsolidatedInvoices = "DaemonNexus:16005";
    public const string PosClosingCancelBlockedByOpenSession = "DaemonNexus:16006";
    public const string PosProfileUserNotAuthorized = "DaemonNexus:16007";
    public const string PosMultipleOpenSessions = "DaemonNexus:16008";
    public const string PosOutdatedOpeningSession = "DaemonNexus:16009";
    public const string PosPostingDateTimeBeforeOpening = "DaemonNexus:16010";

    // Project
    public const string ProjectPercentOutOfRange = "DaemonNexus:13003";
    public const string ProjectTemplateDependencyNotInTemplate = "DaemonNexus:13004";

    // Account
    public const string StockAccountTypeChangeLocked = "DaemonNexus:02085";
    public const string InvalidAccountType = "DaemonNexus:02092";

    // CRM — Prospect
    public const string ProspectAlreadyConverted = "DaemonNexus:17001";

    // CRM — Contract
    public const string ContractAlreadyActive = "DaemonNexus:17002";
    public const string ContractEndDateBeforeStartDate = "DaemonNexus:17009";
    public const string FulfilmentTermsCannotBeModifiedAfterSigning = "DaemonNexus:17010";

    // CRM — Lead & Opportunity Conversion Guards (ERPNext PR #59891, PR #59890)
    public const string LeadAlreadyConverted = "DaemonNexus:17011";
    public const string OpportunityAlreadyHasCustomer = "DaemonNexus:17012";
    public const string OpportunityCustomerAlreadyExists = "DaemonNexus:17013";
    public const string LeadAlreadyInAnotherProspect = "DaemonNexus:17014";
    public const string LeadAlreadyInProspect = "DaemonNexus:17015";
    public const string CompanyMandatoryWhenDataBasedOnAmount = "DaemonNexus:17016";
    public const string LeadIsDisabled = "DaemonNexus:17017";

    // Cost Center Allocation
    public const string CostCenterAllocationSelfReference = "DaemonNexus:02038";
    public const string CostCenterAllocationPercentageOutOfRange = "DaemonNexus:02039";
    public const string CostCenterAllocationDuplicate = "DaemonNexus:02040";
    public const string CostCenterAllocationNoEntries = "DaemonNexus:02041";
    public const string CostCenterAllocationPercentagesNot100 = "DaemonNexus:02042";
    public const string CostCenterAllocationCycleDetected = "DaemonNexus:02043";
    public const string CostCenterAllocationValidFromBeforeGL = "DaemonNexus:02044";

    // Financial Report Template
    public const string FormulaValidationFailed = "DaemonNexus:02045";
    public const string CannotDeleteStandardTemplate = "DaemonNexus:02046";

    // Month End Close
    public const string CannotFreezeFutureDate = "DaemonNexus:02047";

    // Finance Book
    public const string DuplicateDefaultFinanceBook = "DaemonNexus:02088";

    // Authorization Control
    public const string NoApprover = "DaemonNexus:01013";
    public const string SelfApproval = "DaemonNexus:01014";
    public const string DiscountExceeds100 = "DaemonNexus:01015";
    public const string CustomerwiseNeedsCustomer = "DaemonNexus:01016";
    public const string AuthorizationBlocked = "DaemonNexus:01017";
    public const string RecipientEmailRequired = "DaemonNexus:01018";

    // Support — Service Level Agreement
    public const string DuplicateDefaultServiceLevelAgreement = "DaemonNexus:18001";
    public const string ServiceLevelPriorityNotFound = "DaemonNexus:18002";

    // Payment Order
    public const string PaymentOrderHasNoReferences = "DaemonNexus:02050";

    // Unreconcile Payment
    public const string UnreconcilePaymentHasNoAllocations = "DaemonNexus:02051";

    // CRM — Appointment
    public const string AppointmentSlotFull = "DaemonNexus:17003";
    public const string AppointmentNotVerified = "DaemonNexus:17004";
    public const string AppointmentOutsideServiceWindow = "DaemonNexus:17005";

    // CRM — Email Campaign
    public const string EmailCampaignStartDateInPast = "DaemonNexus:17006";
    public const string EmailCampaignDuplicateActive = "DaemonNexus:17007";
    public const string EmailCampaignRecipientMissingEmail = "DaemonNexus:17008";

    // Promotional Scheme
    public const string PromotionalSchemeRequiresSellingOrBuying = "DaemonNexus:03018";
    public const string PromotionalSchemeRequiresSlabs = "DaemonNexus:03019";
    public const string PromotionalSchemeRecursiveWithMixedConditions = "DaemonNexus:03020";
    public const string PromotionalSchemeApplicableForRequiresParty = "DaemonNexus:03021";

    // Manufacturing — Downtime Entry
    public const string DowntimeEntryToTimeBeforeFromTime = "DaemonNexus:10022";

    // Manufacturing — Workstation Working Hours (ERPNext PR #60144 / commit 5d011c5287)
    public const string WorkingHoursOverlap = "DaemonNexus:10035";

    // Manufacturing — Sales Order Line Planning Guard (ERPNext PR #60271 / commit f3ba7ca638)
    public const string SalesOrderQtyExceeded = "DaemonNexus:10036";

    // Manufacturing — BOM Creator
    public const string BomCreatorRequiresItems = "DaemonNexus:10023";
    public const string BomCreatorAlreadyProcessed = "DaemonNexus:10024";

    // Share Transfer
    public const string ShareTransferSellerBuyerSame = "DaemonNexus:02052";
    public const string ShareTransferSharesAlreadyExist = "DaemonNexus:02053";
    public const string ShareTransferSharesDoNotExist = "DaemonNexus:02054";
    public const string ShareTransferCountMismatch = "DaemonNexus:02055";
    public const string ShareTransferAmountMismatch = "DaemonNexus:02056";
    public const string ShareTransferFolioMismatch = "DaemonNexus:02057";
    public const string ShareTransferMissingParty = "DaemonNexus:02058";
    public const string ShareTransferMissingAccount = "DaemonNexus:02059";

    // Monthly Distribution
    public const string MonthlyDistributionMustTotal100 = "DaemonNexus:02060";

    // Master Production Schedule
    public const string MasterProductionScheduleHasNoItems = "DaemonNexus:10025";

    // Tax Withholding Category
    public const string TaxWithholdingRateDateRangeInvalid = "DaemonNexus:03027";
    public const string TaxWithholdingRateOverlap = "DaemonNexus:03028";
    public const string TaxWithholdingNoApplicableRate = "DaemonNexus:03029";
    public const string TaxWithholdingNoAccountForCompany = "DaemonNexus:03030";
    public const string TaxWithholdingDuplicateCompanyAccount = "DaemonNexus:03031";
    public const string TaxWithholdingCategoryNotFound = "DaemonNexus:03032";

    // Sales Forecast
    public const string SalesForecastHasNoSelectedItems = "DaemonNexus:10026";
    public const string SalesForecastAlreadyUsedForMps = "DaemonNexus:10027";
    public const string SalesForecastDemandNumberMustBeGreaterThanZero = "DaemonNexus:10037";
    public const string SalesForecastDeliveryDateBeforeFromDate = "DaemonNexus:10038";
    public const string SalesForecastParentWarehouseInvalid = "DaemonNexus:10039";
    public const string SalesForecastOnlyStockItemsAllowed = "DaemonNexus:10040";
    public const string SalesForecastDemandQtyRequired = "DaemonNexus:10041";
    public const string WorkOrderWarehouseCompanyMismatch = "DaemonNexus:10028"; // was hardcoded "DaemonNexus:10020" (collided with PreviousOperationNotManufactured)
    public const string BomOperationSequenceOutOfOrder = "DaemonNexus:10029"; // was hardcoded "DaemonNexus:10020" (collided with PreviousOperationNotManufactured)
    public const string BomHasNoRouting = "DaemonNexus:10030"; // was hardcoded "DaemonNexus:10017" (collided with BomFgCannotBeSecondaryItem)
    public const string PeriodClosingAccountTypeInvalid = "DaemonNexus:02066"; // was hardcoded "DaemonNexus:02031" (collided with OpeningBalanceGroupAccountBlocked)
    public const string PeriodClosingAccountCurrencyMismatch = "DaemonNexus:02067"; // was hardcoded "DaemonNexus:02032" (collided with OpeningBalanceNoTempAccount)

    // Invoice Discounting
    public const string InvoiceAlreadyDiscounted = "DaemonNexus:02068";
    public const string InvoiceDiscountingOutstandingExceeded = "DaemonNexus:02069";
    public const string InvoiceDiscountingLoanTermsRequired = "DaemonNexus:02070";
    public const string InvoiceDiscountingNoInvoices = "DaemonNexus:02071";

    // General Ledger — P&L cost center enforcement
    public const string CostCenterRequiredForPlAccount = "DaemonNexus:02072";
    public const string RoundOffAccountNotConfigured = "DaemonNexus:02073";

    // Repost Accounting Ledger
    public const string RepostVoucherTypeNotAllowed = "DaemonNexus:02074";
    public const string RepostNoVouchersSelected = "DaemonNexus:02075";
    public const string RepostTooManyVouchers = "DaemonNexus:02076";
    public const string RepostDuplicateVoucher = "DaemonNexus:02077";
    public const string RepostVoucherNotPosted = "DaemonNexus:02078";
    public const string RepostVoucherInClosedFiscalYear = "DaemonNexus:02079";
    public const string RepostAccountingLedgerAlreadyInProgress = "DaemonNexus:02080";
    public const string RepostInvalidStatusForStart = "DaemonNexus:02081";
    public const string RepostVoucherHasDeferredAccounting = "DaemonNexus:02082";
    public const string ProcessPaymentReconciliationAlreadyActive = "DaemonNexus:02083";
    public const string DeferredRevenueBookedOnReturnedInvoice = "DaemonNexus:02098";
    public const string PresentationCurrencyNotCompanyCurrency = "DaemonNexus:02099";
    public const string JournalMultiCurrencyNotChecked = "DaemonNexus:02100";
    public const string JournalLineAmountRequired = "DaemonNexus:02101";
    public const string JournalLineExchangeRateMandatory = "DaemonNexus:02102";

    // Stock Reservation — Settings
    public const string StockReservationDisabled = "DaemonNexus:05062";

    // Selling Settings — Mandatory Linkage
    public const string SalesOrderLinkRequired = "DaemonNexus:03033";
    public const string DeliveryNoteLinkRequired = "DaemonNexus:03034";

    // Maintain Same Rate (Buying/Selling Settings)
    public const string RateMismatchWithReferenceDoc = "DaemonNexus:03035";
    public const string InvalidDiscountPercentage = "DaemonNexus:03036";
    public const string MaxDiscountExceeded = "DaemonNexus:03037";
    public const string ProformaInvoiceDisabled = "DaemonNexus:03038";

    // Item Alternative
    public const string ItemDoesNotAllowAlternatives = "DaemonNexus:05049";
    public const string AlternativeItemStockMismatch = "DaemonNexus:05050";
    public const string DuplicateItemAlternative = "DaemonNexus:05051";

    // Asset Movement & Capitalization
    public const string AssetCompanyMismatch = "DaemonNexus:06001";
    public const string AssetCannotBeMoved = "DaemonNexus:06002";
    public const string AssetMovementSameLocationAndCustodian = "DaemonNexus:06003";
    public const string ConsumedAssetCannotBeTargetAsset = "DaemonNexus:06004";

    // General Company
    public const string CompanyMismatch = "DaemonNexus:01012";

    // Pricing Rules
    public const string AmbiguousPricingRule = "DaemonNexus:11001";

    // Payroll
    public const string DuplicatePayrollEntry = "DaemonNexus:07001";

    // Warehouse
    public const string InvalidParentWarehouse = "DaemonNexus:05052";
    public const string StockClosingDateAlreadyCovered = "DaemonNexus:05053"; // was hardcoded "DaemonNexus:05029" (collided with UomMustBeWholeNumber)
    public const string AttributeRangeInvalid = "DaemonNexus:05054"; // was hardcoded "DaemonNexus:05019" (collided with WarehouseCannotBeDeleted)
    public const string AttributeIncrementInvalid = "DaemonNexus:05055"; // was hardcoded "DaemonNexus:05020" (never registered)
    public const string NumericAttributeCannotHaveTextValues = "DaemonNexus:05056"; // was hardcoded "DaemonNexus:05021" (never registered)
    public const string DuplicateAttributeValue = "DaemonNexus:05057"; // was hardcoded "DaemonNexus:05022" (never registered)

    // Party Validation (gotchas #1004, #1130)
    public const string PartyDisabled = "DaemonNexus:01022";
    public const string PartyFrozen = "DaemonNexus:01021";
    public const string ItemAccountCannotBePartyAccount = "DaemonNexus:02086";
    public const string PartyAccountCurrencyMismatch = "DaemonNexus:02087";
    public const string StaleExchangeRate = "DaemonNexus:02089"; // was "DaemonNexus:02088" (collided with DuplicateDefaultFinanceBook)
    public const string CannotChangeCustomerForQuotationFromOpportunity = "DaemonNexus:01050";
    public const string PaymentRequestAlreadyCreated = "DaemonNexus:02090";
    public const string SameAccountInternalTransfer = "DaemonNexus:02091";
    public const string BankAccountMustBeCompanyAccount = "DaemonNexus:02093";
    public const string BankAccountCompanyMismatch = "DaemonNexus:02094";
    public const string PriceListDisabled = "DaemonNexus:01051";
    public const string CustomerBlocked = "DaemonNexus:01052";
    public const string ItemRestrictedForParty = "DaemonNexus:01053";


    // Item Batch & Retain Sample (PR #58911 / gotcha rules)
    public const string ShelfLifeMustBeGreaterThanZero = "DaemonNexus:05076";
    public const string BatchSeriesMustEndWithHash = "DaemonNexus:05077";
    public const string RetainSampleOnlyForBatchItems = "DaemonNexus:05078";
    public const string SampleQuantityMustBeGreaterThanZero = "DaemonNexus:05079";

    // Raw Material to Finished Good Traceability Mapping (PR #59706 / commit d4f5d39ee8)
    public const string InvalidFinishedGoodMapping = "DaemonNexus:05080";
    public const string FinishedGoodMappingNotAllowedForCancelled = "DaemonNexus:05081";
    public const string FinishedGoodMappingAlreadySet = "DaemonNexus:05082";
    public const string FinishedGoodMappingNotAllowed = "DaemonNexus:05083";

    // Stock Reservation (ERPNext PR #59838 / commit ec3dbd2e37)
    public const string SalesOrderItemDoesNotBelongToOrder = "DaemonNexus:05084";

    // UOM Restrictions (ERPNext PR #59754 / commit 8ba7a8ee34)
    public const string UomNotConfiguredForItem = "DaemonNexus:05085";

    // Stock Closing Entry (ERPNext PR #60127 / commit b1bea37695)
    public const string StockClosingFutureDateNotAllowed = "DaemonNexus:05086";
    public const string StockClosingCannotRegenerateWithLaterClosing = "DaemonNexus:05087";
    public const string StockClosingCannotCancelWithLaterClosing = "DaemonNexus:05088";
    public const string StockClosingMustBeSubmittedToGenerate = "DaemonNexus:05089";
    public const string StockClosingCompanyRequired = "DaemonNexus:05090";

    // Item Stock UOM and Maintain Stock Guards (ERPNext PR #60318 / commit 56d058f26c)
    public const string CannotChangeStockUom = "DaemonNexus:05091";
    public const string CannotChangeMaintainStock = "DaemonNexus:05092";

    // Shipment Parcel Template, Opening Stock, Variant Copy & Work Order Alternative Guards (PR #60132, #60319, #60128, #60130)
    public const string ParcelTemplateDimensionsMustBePositive = "DaemonNexus:05093";
    public const string OpeningStockRequiresSerialNoSeries = "DaemonNexus:05094";
    public const string OpeningStockRequiresCreateNewBatch = "DaemonNexus:05095";
    public const string InvalidVariantCopyField = "DaemonNexus:05096";
    public const string WorkOrderDoesNotAllowAlternativeItems = "DaemonNexus:05097";
    public const string ItemIsNotAlternativeOfOriginal = "DaemonNexus:05098";

    // Asset Maintenance Team (ERPNext PR #60036 / commit ba3dfc7989, 95bec1a0ed)
    public const string MaintenanceManagerMustBeMember = "DaemonNexus:15011";
    public const string CannotRemoveTeamMemberWithTasks = "DaemonNexus:15012";

    // Putaway Rule & Stock Entry Guards (ERPNext PR #60426, #60421)
    public const string PutawayRuleWarehouseInvalid = "DaemonNexus:05099";
    public const string ItemNotStockItem = "DaemonNexus:05100";
    public const string ManufactureUnvaluedOutput = "DaemonNexus:10042";
    public const string WorkOrderExcessReturn = "DaemonNexus:10043";

    // Workstation Job Card Validation (ERPNext PR #60595 / commit da8343617a)
    public const string JobCardNotOpen = "DaemonNexus:10044";
    public const string JobCardWorkstationMismatch = "DaemonNexus:10045";

    // Asset Maintenance Review Guards (ERPNext PR #59998 / commit ea529f57d2, 9ecd9425fb, etc.)
    public const string AssetMustBeSubmitted = "DaemonNexus:15013";
    public const string StartDateMustBeLessThanEndDate = "DaemonNexus:15014";
    public const string NextDueDateCannotBeBeforeStartDate = "DaemonNexus:15015";
    public const string AssigneeNotInMaintenanceTeam = "DaemonNexus:15016";
    public const string CannotDeleteWithCompletedLogs = "DaemonNexus:15017";

    // Stock Entry & Disassembly Guards (ERPNext PR #60421 / commit 00ca106bf5)
    public const string DisassembleItemNotInBom = "DaemonNexus:05101";
    public const string ManufactureCannotBeLessThanDisassembled = "DaemonNexus:10046";

    // BOM Comparison (ERPNext PR #60755 / commit 5461b27589 / 1795a37bef)
    public const string BomDiffSameBom = "DaemonNexus:10047";

    // Work Order & Stock Entry Bugfixes (ERPNext PR #60647)
    public const string BatchSizeCannotBeNegative = "DaemonNexus:10048";
    public const string StockEntryAgainstClosedWorkOrder = "DaemonNexus:05102";
    public const string WorkOrderStatusTransitionRestricted = "DaemonNexus:10049";

    // Job Card Review Guards (ERPNext PR #60650)
    public const string SubmitJobCardBeforeManufacture = "DaemonNexus:10050";

    // Batch Warehouse Permissions (ERPNext PR #64314)
    public const string WarehouseAccessRestricted = "DaemonNexus:05104";

    // Stock Reservation Serial/Batch Guard (ERPNext commit 43c3dc5428)
    public const string UsedReservationSerialBatchImmutable = "DaemonNexus:05105";
}


