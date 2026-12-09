// File generated from our OpenAPI spec
namespace Stripe.Tax
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using System.Threading;
    using System.Threading.Tasks;

    public class CertificateService : Service,
        ICreatable<Certificate, CertificateCreateOptions>,
        IDeletable<Certificate, CertificateDeleteOptions>,
        IListable<Certificate, CertificateListOptions>,
        IRetrievable<Certificate, CertificateGetOptions>
    {
        public CertificateService()
        {
        }

        internal CertificateService(ApiRequestor requestor)
            : base(requestor)
        {
        }

        public CertificateService(IStripeClient client)
            : base(client)
        {
        }

        /// <summary>
        /// <p>Creates a Tax Certificate associated with a tax exemption. Before creating the
        /// certificate, <a href="https://stripe.com/api/files/create">upload a file</a> with
        /// purpose <c>tax_certificate</c>. A tax exemption can have at most one certificate with
        /// <c>deleted</c> set to <c>false</c>. Creating another certificate returns a
        /// <c>tax_exemption_already_has_certificate</c> error. To replace a certificate, upload the
        /// new file, delete the existing certificate, then create a new certificate. If creation
        /// fails after deletion, the exemption has no certificate until a create succeeds. Removing
        /// or replacing a certificate doesn’t change the exemption or its tax treatment.</p>.
        /// </summary>
        public virtual Certificate Create(CertificateCreateOptions options, RequestOptions requestOptions = null)
        {
            return this.Request<Certificate>(BaseAddress.Api, HttpMethod.Post, $"/v1/tax/certificates", options, requestOptions);
        }

        /// <summary>
        /// <p>Creates a Tax Certificate associated with a tax exemption. Before creating the
        /// certificate, <a href="https://stripe.com/api/files/create">upload a file</a> with
        /// purpose <c>tax_certificate</c>. A tax exemption can have at most one certificate with
        /// <c>deleted</c> set to <c>false</c>. Creating another certificate returns a
        /// <c>tax_exemption_already_has_certificate</c> error. To replace a certificate, upload the
        /// new file, delete the existing certificate, then create a new certificate. If creation
        /// fails after deletion, the exemption has no certificate until a create succeeds. Removing
        /// or replacing a certificate doesn’t change the exemption or its tax treatment.</p>.
        /// </summary>
        public virtual Task<Certificate> CreateAsync(CertificateCreateOptions options, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<Certificate>(BaseAddress.Api, HttpMethod.Post, $"/v1/tax/certificates", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Deletes a Tax Certificate without deleting its uploaded file. You can reuse the file
        /// to create another certificate, and you can still retrieve the deleted certificate.</p>.
        /// </summary>
        public virtual Certificate Delete(string id, CertificateDeleteOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<Certificate>(BaseAddress.Api, HttpMethod.Delete, $"/v1/tax/certificates/{WebUtility.UrlEncode(id)}", options, requestOptions);
        }

        /// <summary>
        /// <p>Deletes a Tax Certificate without deleting its uploaded file. You can reuse the file
        /// to create another certificate, and you can still retrieve the deleted certificate.</p>.
        /// </summary>
        public virtual Task<Certificate> DeleteAsync(string id, CertificateDeleteOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<Certificate>(BaseAddress.Api, HttpMethod.Delete, $"/v1/tax/certificates/{WebUtility.UrlEncode(id)}", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Retrieves a Tax Certificate. Deleted certificates remain retrievable with all their
        /// fields and <c>deleted</c> set to <c>true</c>.</p>.
        /// </summary>
        public virtual Certificate Get(string id, CertificateGetOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<Certificate>(BaseAddress.Api, HttpMethod.Get, $"/v1/tax/certificates/{WebUtility.UrlEncode(id)}", options, requestOptions);
        }

        /// <summary>
        /// <p>Retrieves a Tax Certificate. Deleted certificates remain retrievable with all their
        /// fields and <c>deleted</c> set to <c>true</c>.</p>.
        /// </summary>
        public virtual Task<Certificate> GetAsync(string id, CertificateGetOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<Certificate>(BaseAddress.Api, HttpMethod.Get, $"/v1/tax/certificates/{WebUtility.UrlEncode(id)}", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Lists a tax exemption’s certificates, ordered from newest to oldest. The list
        /// excludes deleted certificates. The paginated list contains zero or one certificate.</p>.
        /// </summary>
        public virtual StripeList<Certificate> List(CertificateListOptions options = null, RequestOptions requestOptions = null)
        {
            return this.Request<StripeList<Certificate>>(BaseAddress.Api, HttpMethod.Get, $"/v1/tax/certificates", options, requestOptions);
        }

        /// <summary>
        /// <p>Lists a tax exemption’s certificates, ordered from newest to oldest. The list
        /// excludes deleted certificates. The paginated list contains zero or one certificate.</p>.
        /// </summary>
        public virtual Task<StripeList<Certificate>> ListAsync(CertificateListOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.RequestAsync<StripeList<Certificate>>(BaseAddress.Api, HttpMethod.Get, $"/v1/tax/certificates", options, requestOptions, cancellationToken);
        }

        /// <summary>
        /// <p>Lists a tax exemption’s certificates, ordered from newest to oldest. The list
        /// excludes deleted certificates. The paginated list contains zero or one certificate.</p>.
        /// </summary>
        public virtual IEnumerable<Certificate> ListAutoPaging(CertificateListOptions options = null, RequestOptions requestOptions = null)
        {
            return this.ListRequestAutoPaging<Certificate>($"/v1/tax/certificates", options, requestOptions);
        }

        /// <summary>
        /// <p>Lists a tax exemption’s certificates, ordered from newest to oldest. The list
        /// excludes deleted certificates. The paginated list contains zero or one certificate.</p>.
        /// </summary>
        public virtual IAsyncEnumerable<Certificate> ListAutoPagingAsync(CertificateListOptions options = null, RequestOptions requestOptions = null, CancellationToken cancellationToken = default)
        {
            return this.ListRequestAutoPagingAsync<Certificate>($"/v1/tax/certificates", options, requestOptions, cancellationToken);
        }
    }
}
