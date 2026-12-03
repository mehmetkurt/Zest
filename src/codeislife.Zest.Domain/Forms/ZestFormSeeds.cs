using codeislife.Zest.Core.Forms;

namespace codeislife.Zest.Domain.Forms;

/// <summary>Forms seed tanımları — iletişim + teklif (quote-form) + partner (ikincil).</summary>
public static class ZestFormSeeds
{
    public const string ContactSlug = "iletisim";
    public const string QuoteSlug = "teklif";
    public const string PartnerSlug = "partner";

    /// <summary>Inbox / Public filtre için bilinen seed slug’ları (sıra sabit).</summary>
    public static IReadOnlyList<string> InboxFilterSlugs { get; } =
        [QuoteSlug, PartnerSlug, ContactSlug];

    public static FormDefinition CreateContactForm(Guid? id = null, DateTimeOffset? utcNow = null) =>
        FormDefinition.Create(
            name: "İletişim",
            slug: ContactSlug,
            description: "Varsayılan iletişim formu (seed).",
            fields:
            [
                FormField.Create("name", "Ad Soyad", FormFieldType.Text, required: true, sortOrder: 1),
                FormField.Create("email", "E-posta", FormFieldType.Email, required: true, sortOrder: 2),
                FormField.Create("message", "Mesaj", FormFieldType.TextArea, required: true, sortOrder: 3)
            ],
            publish: true,
            id: id,
            utcNow: utcNow);

    public static FormDefinition CreateQuoteForm(Guid? id = null, DateTimeOffset? utcNow = null) =>
        FormDefinition.Create(
            name: "Teklif Al",
            slug: QuoteSlug,
            description: "Ürün teklif formu — telefon + KVKK onay; quote-form widget (seed).",
            fields:
            [
                FormField.Create("name", "Ad Soyad", FormFieldType.Text, required: true, sortOrder: 1,
                    placeholder: "Adınız Soyadınız"),
                FormField.Create("phone", "Telefon", FormFieldType.Text, required: true, sortOrder: 2,
                    placeholder: "05xx xxx xx xx"),
                FormField.Create("email", "E-posta", FormFieldType.Email, required: false, sortOrder: 3),
                FormField.Create("product", "Ürün", FormFieldType.Text, required: false, sortOrder: 4,
                    placeholder: "Ürün adı veya slug"),
                FormField.Create("message", "Mesaj / not", FormFieldType.TextArea, required: false, sortOrder: 5),
                FormField.Create("kvkk", "KVKK onayı", FormFieldType.Checkbox, required: true, sortOrder: 6)
            ],
            publish: true,
            id: id,
            utcNow: utcNow);

    /// <summary>
    /// İkincil markasız şablon — genel iletişim / işbirliği; quote-form widget’tan bağımsız.
    /// Müşteri «bayilik» markası aşama hedefi değil.
    /// </summary>
    public static FormDefinition CreatePartnerForm(Guid? id = null, DateTimeOffset? utcNow = null) =>
        FormDefinition.Create(
            name: "İşbirliği",
            slug: PartnerSlug,
            description: "İkincil form seed — genel iletişim / partner şablonu (markasız).",
            fields:
            [
                FormField.Create("name", "Ad Soyad", FormFieldType.Text, required: true, sortOrder: 1,
                    placeholder: "Adınız Soyadınız"),
                FormField.Create("company", "Kurum / firma", FormFieldType.Text, required: false, sortOrder: 2,
                    placeholder: "Opsiyonel"),
                FormField.Create("email", "E-posta", FormFieldType.Email, required: true, sortOrder: 3),
                FormField.Create("phone", "Telefon", FormFieldType.Text, required: false, sortOrder: 4,
                    placeholder: "05xx xxx xx xx"),
                FormField.Create("topic", "Konu", FormFieldType.Select, required: true, sortOrder: 5,
                    options: ["Genel", "İşbirliği", "Destek"]),
                FormField.Create("message", "Mesaj", FormFieldType.TextArea, required: true, sortOrder: 6),
                FormField.Create("kvkk", "KVKK onayı", FormFieldType.Checkbox, required: true, sortOrder: 7)
            ],
            publish: true,
            id: id,
            utcNow: utcNow);
}
