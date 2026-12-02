using StandingOut.Data.Enums;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Models = StandingOut.Data.Models;

namespace StandingOut.Shared.Integrations.Stripe
{
    public class StripeHelper : IStripeHelper
    {
        private string _ApiKey;
        private string _ConnectClientId;
        private CustomerService _CustomerService;
        private PaymentMethodService _PaymentMethodService;
        private PaymentIntentService _PaymentIntentService;
        private RefundService _RefundService;
        private SubscriptionService _SubscriptionService;
        private PlanService _PlanService;
        private InvoiceService _InvoiceService;
        private CouponService _CouponService;
        private AccountService _AccountService;
        private AccountLinkService _AccountLinkService;
        private AccountExternalAccountService _ExternalAccountService;
        private AccountLoginLinkService _LoginLinkService;
        private TransferService _TransferService;
        private TransferReversalService _TransferReversalService;
        private PayoutService _PayoutService;
        private BalanceService _BalanceService;
        

        public StripeHelper(string apiKey, string connectClientId)
        {
            _ApiKey = apiKey;
            _ConnectClientId = connectClientId;
            StripeConfiguration.ApiKey = _ApiKey;


            _CustomerService = new CustomerService();
            _PaymentMethodService = new PaymentMethodService();
            _PaymentIntentService = new PaymentIntentService();
            _RefundService = new RefundService();
            _SubscriptionService = new SubscriptionService();
            _PlanService = new PlanService();
            _InvoiceService = new InvoiceService();
            _CouponService = new CouponService();
            _AccountService = new AccountService();
            _AccountLinkService = new AccountLinkService();
            _ExternalAccountService = new AccountExternalAccountService();
            _LoginLinkService = new AccountLoginLinkService();
            _TransferService = new TransferService();
            _TransferReversalService = new TransferReversalService();
            _PayoutService = new PayoutService();
            _BalanceService = new BalanceService();
            
        }

        public async Task<Customer> CreateCustomer(string name, string email, string paymentMethodId)
        {
            var customerCreateOptions = new CustomerCreateOptions
            {
                Email = email,
                Description = string.Format("{0} - ({1})", name, email)
            };

            var stripeCustomer = await _CustomerService.CreateAsync(customerCreateOptions);
            await CreatePaymentMethod(stripeCustomer.Id, paymentMethodId);

            var customerUpdateOptions = new CustomerUpdateOptions
            {
                InvoiceSettings = new CustomerInvoiceSettingsOptions()
                {
                    DefaultPaymentMethod = paymentMethodId
                }
            };
            stripeCustomer = await _CustomerService.UpdateAsync(stripeCustomer.Id, customerUpdateOptions);

            return stripeCustomer;
        }

        public async Task<StripeList<PaymentMethod>> GetPaymentMethods(string customerId, int limit = 100, string type = "card")
        {
            if (limit > 100 || limit < 1)
                throw new Exception("Limit cannot be more than 100 or less than 1.");

            var options = new PaymentMethodListOptions()
            {
                Customer = customerId,
                Limit = limit,
                Type = type
            };

            return await _PaymentMethodService.ListAsync(options);
        }

        public async Task<PaymentMethod> GetPaymentMethod(string paymentMethodId)
        {
            return await _PaymentMethodService.GetAsync(paymentMethodId);
        }

        public async Task<PaymentMethod> CreatePaymentMethod(string customerId, string paymentMethodId)
        {
            var options = new PaymentMethodAttachOptions()
            {
                Customer = customerId,
            };

            var paymentMethod = await _PaymentMethodService.AttachAsync(paymentMethodId, options);

            var customerUpdateOptions = new CustomerUpdateOptions
            {
                InvoiceSettings = new CustomerInvoiceSettingsOptions()
                {
                    DefaultPaymentMethod = paymentMethodId
                }
            };
            await _CustomerService.UpdateAsync(customerId, customerUpdateOptions);

            return paymentMethod;
        }

        public async Task DeletePaymentMethod(string customerId, string paymentMethodId)
        {
            await _PaymentMethodService.DetachAsync(paymentMethodId);
        }

        public async Task<StripeList<PaymentIntent>> GetPaymentIntents(string customerId = null, int limit = 10, string endingBeforeId = null, string startingAfterId = null)
        {
            if (limit > 100 || limit < 1)
                throw new Exception("Limit cannot be more than 100 or less than 1.");

            var options = new PaymentIntentListOptions()
            {
                Customer = customerId,
                Limit = limit,
                EndingBefore = endingBeforeId,
                StartingAfter = startingAfterId
            };

            return await _PaymentIntentService.ListAsync(options);
        }

        public async Task<PaymentIntent> GetPaymentIntent(string paymentIntentId)
        {
            var paymentIntent = await _PaymentIntentService.GetAsync(paymentIntentId);
            return paymentIntent;
        }

        public async Task DeletePaymentIntent(string paymentIntentId)
        {
            await _PaymentIntentService.CancelAsync(paymentIntentId);
        }
        public async Task<PaymentIntent> ConfirmPaymentIntent(string paymentIntentId)
        {
            try
            {
                var options = new PaymentIntentConfirmOptions();
                PaymentIntent pi= await _PaymentIntentService.ConfirmAsync(paymentIntentId, options);
                return pi;
            }
            catch (StripeException e)
            {
                #region Stripe Error Type
                switch (e.StripeError.Type)
                {
                    case "card_error":
                        break;
                    case "api_connection_error":
                        break;
                    case "api_error":
                        break;
                    case "authentication_error":
                        break;
                    case "invalid_request_error":
                        break;
                    case "rate_limit_error":
                        break;
                    case "validation_error":
                        break;
                    default:
                        // Unknown Error Type
                        break;
                }
                #endregion

                //PaymentIntent pi = new PaymentIntent();
                return e.StripeError.PaymentIntent;
            }
        }

        public async Task<PaymentIntent> GetUpdatePaymentIntent(string paymentIntentId, string customerId, string paymentMethodId, decimal amount)
        {
            var options = new PaymentIntentUpdateOptions()
            {
                Customer = customerId,
                PaymentMethod = paymentMethodId,
                Amount = (long)decimal.Multiply(amount, 100),
                Currency = "gbp",
                SetupFutureUsage = "off_session",
                //Confirm = true,                
            };

            var paymentIntent = await _PaymentIntentService.UpdateAsync(paymentIntentId, options);

            return paymentIntent;
        }

        public async Task<PaymentIntent> CreatePaymentIntent(string paymentMethodId, decimal amount, string customerId = null, Dictionary<string, string> metadata = null,
            bool offSession = true, bool confirm = false, string tutorId = null, string connectedAccount = null, decimal? transferAmount = null)
        {
            var options = new PaymentIntentCreateOptions()
            {
                Customer = customerId,
                PaymentMethod = paymentMethodId,
                Amount = (long)decimal.Multiply(amount, 100),
                Currency = "gbp",
                SetupFutureUsage = offSession ? "off_session" : "on_session",
                Metadata = metadata,
                Confirm = false,
                TransferGroup = tutorId
            };

            // NOTE: If connectedAccount is null, then the transferAmount charge is not created on the PaymentIntent and the TransferId wont save to the Attendee record
            // Change - TransferData limited to single transfer/charge. Use TransferCreateOptions method instead, ALSO we can create a transferService.Create(transferOptions) specifying the a Transfer Group(LATER)
            if (!string.IsNullOrWhiteSpace(connectedAccount) && transferAmount.HasValue && transferAmount.Value > 0)
            {
                options.TransferData = new PaymentIntentTransferDataOptions
                {
                    Amount = (long)decimal.Multiply(transferAmount.Value, 100),
                    Destination = connectedAccount
                };
            }

            var paymentIntent = await _PaymentIntentService.CreateAsync(options);
            return paymentIntent;
        }

        // Now OrderId is use as TransferGroup.. (instead of assuming a TutorId)
        // Refer to TransferGroup ie OrderId for creating Transfers against. This links back transfers to an Order
        // Refer to OrderId for creating Transfers against a Transfer Group (OrderId)
        // https://stripe.com/docs/connect/charges-transfers
        public async Task<PaymentIntent> CreatePaymentIntent(string paymentMethodId, decimal amount, Models.StripeCountry stripeCountry, string customerId = null, Dictionary<string, string> metadata = null,
            bool offSession = true, bool confirm = false, string orderId = null)
        {
            var options = new PaymentIntentCreateOptions()
            {
                Customer = customerId,
                PaymentMethod = paymentMethodId,
                Amount = (long)decimal.Multiply(amount, stripeCountry.DecimalMultiplier),
                Currency = stripeCountry.CurrencyCode,
                SetupFutureUsage = offSession ? "off_session" : "on_session",
                Metadata = metadata,
                Confirm = false,
                TransferGroup = orderId
            };
            var paymentIntent = await _PaymentIntentService.CreateAsync(options);
            return paymentIntent;
        }

        public async Task<Transfer> CreateTransferToVendor(decimal amount, string destinationConnectedAccountId,
            string OrderIdAsTransferGroup, string transferDescription, string originalPaymentIntent, Models.StripeCountry stripeCountry)
        {
            //var vendorBalance = await GetBalance(destinationConnectedAccountId);
            var pi = await GetPaymentIntent(originalPaymentIntent);
            //var chargeId = pi.Charges.First().Id;
            var chargeId = pi.LatestChargeId;

            var transferOptions = new TransferCreateOptions()
            {
                Amount = (long)decimal.Multiply(amount, stripeCountry.DecimalMultiplier),
                Currency = stripeCountry.CurrencyCode,
                Destination = destinationConnectedAccountId,
                TransferGroup = OrderIdAsTransferGroup,
                SourceTransaction = chargeId,
                Description = transferDescription,
            };



            var transfer = await _TransferService.CreateAsync(transferOptions);
            return transfer;
        }


        #region Old Code stripe.net v35.17
        // NOTE: can issue refund against a paymentIntentId instead of ChargeId
        //public async Task<(Refund, bool)> RefundPaymentIntent(string paymentIntentId, long? refundAmountInCents)
        //{
        //    var paymentIntent = await GetPaymentIntent(paymentIntentId);
        //    if (!paymentIntent.Charges.Any()) return (null, false);
        //    try
        //    {
        //        var options = new RefundCreateOptions()
        //        {
        //            Amount = refundAmountInCents ?? paymentIntent.Charges.FirstOrDefault()?.Amount,
        //            Charge = paymentIntent.Charges.FirstOrDefault()?.Id,
        //            ReverseTransfer = true,
        //            RefundApplicationFee = true
        //        };
        //        var refund = await _RefundService.CreateAsync(options);
        //        return (refund, true);
        //    }
        //    catch (StripeException e)
        //    {
        //        if (e.StripeError.Error.Contains("invalid_request_error"))
        //        {
        //            return (null, true);
        //        }
        //        return (null, false);
        //        #region Stripe Error Type
        //        //switch (e.StripeError.ErrorType)
        //        //{
        //        //    case "card_error":
        //        //        break;
        //        //    case "api_connection_error":
        //        //        break;
        //        //    case "api_error":
        //        //        break;
        //        //    case "authentication_error":
        //        //        break;
        //        //    case "invalid_request_error":
        //        //        break;
        //        //    case "rate_limit_error":
        //        //        break;
        //        //    case "validation_error":
        //        //        break;
        //        //    default:
        //        //        // Unknown Error Type
        //        //        break;
        //        //} 
        //        #endregion
        //    }
        //} 
        #endregion
        #region New Code stripe.net v51.0
        public async Task<(Refund, bool)> RefundPaymentIntent(string paymentIntentId, long? refundAmountInCents)
        {
            var paymentIntent = await GetPaymentIntent(paymentIntentId);

            if (string.IsNullOrEmpty(paymentIntent.LatestChargeId))
                return (null, false);

            try
            {
                var options = new RefundCreateOptions()
                {
                    Charge = paymentIntent.LatestChargeId,
                    Amount = refundAmountInCents ?? paymentIntent.AmountReceived,
                    ReverseTransfer = true,
                    RefundApplicationFee = true
                };

                var refund = await _RefundService.CreateAsync(options);
                return (refund, true);
            }
            catch (StripeException e)
            {
                if (e.StripeError?.Type == "invalid_request_error")
                {
                    return (null, true);
                }

                return (null, false);
            }
        } 
        #endregion

        public async Task<Subscription> CreateSubscription(SubscriptionCreateOptions subscription)
        {
            return await _SubscriptionService.CreateAsync(subscription);
        }

        public async Task<Plan> GetPlan(string planId)
        {
            return await _PlanService.GetAsync(planId);
        }

        public async Task<Invoice> GetInvoice(string invoiceId)
        {
            var options = new InvoiceGetOptions
            {
                Expand = new List<string>
                {
                    "payments",
                    "payments.data.payment"
                }
            };

            return await _InvoiceService.GetAsync(invoiceId, options);
            //return await _InvoiceService.GetAsync(invoiceId);
        }

        public async Task<Invoice> PayStripeInvoice(string stripeInvoiceId)
        {
            var stripeInvoice = await _InvoiceService.PayAsync(stripeInvoiceId);
            return stripeInvoice;
        }

        public async Task<Coupon> GetCoupon(string couponId)
        {
            return await _CouponService.GetAsync(couponId);
        }

        public async Task<Customer> GetCustomer(string customerId)
        {
            return await _CustomerService.GetAsync(customerId);
        }

        public async Task<Subscription> GetSubscription(string subscriptionId)
        {
            return await _SubscriptionService.GetAsync(subscriptionId);
        }

        public async Task CancelSubscription(string subscriptionId)
        {
            await _SubscriptionService.CancelAsync(subscriptionId, null);
        }


        #region Stripe Connect
        #region Old Stripe.net v35.17
        /*
        public async Task<string> GenerateStripeConnectOAuth(string redirectUrl, Models.Tutor tutor, Models.User user)
        {
            string baseUrl = $"https://connect.stripe.com/express/oauth/authorize?redirect_uri={redirectUrl}&client_id={_ConnectClientId}&state={tutor.TutorId}";

            //we specifically only want to allow transfers (money to the account)
            baseUrl += "&suggested_capabilities[]=transfers";

            //prefill any form inputs we can
            baseUrl += $"&stripe_user[email]={user.Email}";
            baseUrl += $"&stripe_user[first_name]={user.FirstName}";
            baseUrl += $"&stripe_user[last_name]={user.LastName}";
            baseUrl += $"&default_currency=" + user.StripeCountry.CurrencyCode;
            baseUrl += $"&stripe_user[url]=2utoring.com";

            if (user.DateOfBirth != null)
            {
                baseUrl += $"&stripe_user[dob_day]={user.DateOfBirth.Value.ToString("dd")}";
                baseUrl += $"&stripe_user[dob_month]={user.DateOfBirth.Value.ToString("MM")}";
                baseUrl += $"&stripe_user[dob_year]={user.DateOfBirth.Value.ToString("yyyy")}";
            }

            return baseUrl;
        }
        public async Task<string> GenerateStripeConnectOAuth(string redirectUrl, Models.Company company, Models.User user)
        {
            string baseUrl = $"https://connect.stripe.com/express/oauth/authorize?redirect_uri={redirectUrl}&client_id={_ConnectClientId}&state={company.CompanyId}";

            //we specifically only want to allow transfers (money to the account)
            baseUrl += "&suggested_capabilities[]=transfers";

            //prefill any form inputs we can
            baseUrl += $"&stripe_user[email]={user.Email}";
            baseUrl += $"&stripe_user[first_name]={user.FirstName}";
            baseUrl += $"&stripe_user[last_name]={user.LastName}";
            baseUrl += $"&default_currency=" + user.StripeCountry.CurrencyCode;
            baseUrl += $"&stripe_user[url]=2utoring.com";

            if (user.DateOfBirth != null)
            {
                baseUrl += $"&stripe_user[dob_day]={user.DateOfBirth.Value.ToString("dd")}";
                baseUrl += $"&stripe_user[dob_month]={user.DateOfBirth.Value.ToString("MM")}";
                baseUrl += $"&stripe_user[dob_year]={user.DateOfBirth.Value.ToString("yyyy")}";
            }

            return baseUrl;
        }
        public async Task<OAuthToken> AuthenticateStripeConnectResponse(string code)
        {
            var options = new OAuthTokenCreateOptions
            {
                GrantType = "authorization_code",
                Code = code,
            };

            var service = new OAuthTokenService();
            var response = service.Create(options);

            return response;
        } 
        */
        #endregion
        #region New Stripe.net 51.0
        #region Minimul version
        public async Task<Account> CreateExpressAccount(Models.User user)
        {
            string BusinessType= user.UserType == UserRoleType.Company ? "company" : "individual";
            var options = new AccountCreateOptions
            {
                Type = "express",
                Country = user.StripeCountry.Code,
                Email = user.Email,
                BusinessType = BusinessType,
                Capabilities = new AccountCapabilitiesOptions
                {
                    Transfers = new AccountCapabilitiesTransfersOptions
                    {
                        Requested = true
                    }
                }
            };

            return await _AccountService.CreateAsync(options);
        }
        //public async Task<Account> CreateExpressAccountForTutor(Models.Tutor tutor, Models.User user)
        //{
        //    var options = new AccountCreateOptions
        //    {
        //        Type = "express",
        //        Country = user.StripeCountry.Code,
        //        Email = user.Email,
        //        BusinessType = "individual",
        //        Capabilities = new AccountCapabilitiesOptions
        //        {
        //            Transfers = new AccountCapabilitiesTransfersOptions
        //            {
        //                Requested = true
        //            }
        //        }
        //    };

        //    return await _AccountService.CreateAsync(options);
        //}
        //public async Task<Account> CreateExpressAccountForCompany(Models.Company company, Models.User user)
        //{
        //    var options = new AccountCreateOptions
        //    {
        //        Type = "express",
        //        Country = user.StripeCountry.Code,
        //        Email = user.Email,
        //        BusinessType = "company",
        //        Capabilities = new AccountCapabilitiesOptions
        //        {
        //            Transfers = new AccountCapabilitiesTransfersOptions
        //            {
        //                Requested = true
        //            }
        //        }
        //    };
        //    Account account = null;
        //    try
        //    {
        //         account = await _AccountService.CreateAsync(options);
        //    }
        //    catch (Exception ex)
        //    {

        //        throw;
        //    }
        //    return account;
        //}
        public async Task<string> CreateExpressOnboardingLink(string stripeAccountId, string refreshUrl, string returnUrl)
        {
            var options = new AccountLinkCreateOptions
            {
                Account = stripeAccountId,
                RefreshUrl = refreshUrl,
                ReturnUrl = returnUrl,
                Type = "account_onboarding"
            };

            var accountLink = await _AccountLinkService.CreateAsync(options);
            return accountLink.Url;
        }
        public async Task<bool> IsAccountOnboardingComplete(string stripeAccountId)
        {
            var account = await _AccountService.GetAsync(stripeAccountId);
            return account != null && account.DetailsSubmitted == true && account.PayoutsEnabled == true;
        }
        
        #endregion
        #endregion

        public async Task<Account> GetAccount(Models.Tutor tutor)
        {
            return await _AccountService.GetAsync(tutor.StripeConnectAccountId);
        }

        public async Task<List<BankAccount>> GetAccountsBankAccounts(string UserStripeConnectClientId, int limit = 100)
        {
            var options = new AccountExternalAccountListOptions
            {
                Limit = limit,
            };
            options.AddExtraParam("object", "bank_account");

            var all = await _ExternalAccountService.ListAsync(UserStripeConnectClientId, options);
            List<BankAccount> banksAccounts = all.Data.Where(o => o.Object == "bank_account").Select(o => (BankAccount)o).ToList();

            return banksAccounts;
        }

        //For Comapny
        //public async Task<List<BankAccount>> GetAccountsBankAccounts(Models.Company company, int limit = 100)
        //{
        //    var options = new AccountExternalAccountListOptions
        //    {
        //        Limit = limit,
        //    };
        //    options.AddExtraParam("object", "bank_account");

        //    var all = await _ExternalAccountService.ListAsync(company.StripeConnectAccountId, options);
        //    List<BankAccount> banksAccounts = all.Data.Where(o => o.Object == "bank_account").Select(o => (BankAccount)o).ToList();

        //    return banksAccounts;
        //}

        public async Task<LoginLink> GenerateLoginLink(string StripeConnectAccountId)
        {
            return await _LoginLinkService.CreateAsync(StripeConnectAccountId);
        }
        //public async Task<LoginLink> GenerateLoginLink(Models.Tutor tutor)
        //{
        //    return await _LoginLinkService.CreateAsync(tutor.StripeConnectAccountId);
        //}
        //public async Task<LoginLink> GenerateLoginLink(Models.Company company)
        //{
        //    return await _LoginLinkService.CreateAsync(company.StripeConnectAccountId);
        //}

        public async Task UpdateAccount(string StripeConnectAccountId, AccountUpdateOptions options)
        {
            await _AccountService.UpdateAsync(StripeConnectAccountId, options);
        }
        //public async Task UpdateAccount(Models.Tutor tutor, AccountUpdateOptions options)
        //{
        //    await _AccountService.UpdateAsync(tutor.StripeConnectAccountId, options);
        //}

        ////For Company
        //public async Task UpdateAccount(Models.Company company, AccountUpdateOptions options)
        //{
        //    await _AccountService.UpdateAsync(company.StripeConnectAccountId, options);
        //}

        public async Task<Transfer> GetTransfer(string transferId)
        {
            return await _TransferService.GetAsync(transferId);
        }

        public async Task<TransferReversal> CancelTransfer(string transferId)
        {
            return await _TransferReversalService.CreateAsync(transferId);
        }

        public async Task<Payout> CreatePayout(Models.Tutor tutor, PayoutCreateOptions options)
        {
            var requestOptions = new RequestOptions()
            {
                StripeAccount = tutor.StripeConnectAccountId
            };

            return await _PayoutService.CreateAsync(options, requestOptions);
        }
        public async Task<Payout> CreatePayout(string stripeConnectAccountId, PayoutCreateOptions options)
        {
            var requestOptions = new RequestOptions()
            {
                StripeAccount = stripeConnectAccountId
            };

            return await _PayoutService.CreateAsync(options, requestOptions);
        }


        public async Task<Balance> GetBalance(Models.Tutor tutor)
        {
            var requestOptions = new RequestOptions()
            {
                StripeAccount = tutor.StripeConnectAccountId
            };
            return await _BalanceService.GetAsync(requestOptions);
        }
        public async Task<Balance> GetBalance(string stripeConnectAccountId)
        {
            var requestOptions = new RequestOptions()
            {
                StripeAccount = stripeConnectAccountId
            };
            return await _BalanceService.GetAsync(requestOptions);
        }
        #endregion

        


        public void Dispose()
        {
            _CustomerService = null;
            _PaymentMethodService = null;
            _PaymentIntentService = null;
            _RefundService = null;
            _SubscriptionService = null;
            _PlanService = null;
            _InvoiceService = null;
            _CouponService = null;
            _AccountService = null;
            _AccountLinkService = null;
            _ExternalAccountService = null;
            _LoginLinkService = null;
            _TransferService = null;
            _PayoutService = null;
            _BalanceService = null;

            GC.Collect();
        }
    }
}
