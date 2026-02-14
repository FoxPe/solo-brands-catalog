using Microsoft.AspNetCore.Mvc;
using SoloBrandsCatalog.Models;

namespace SoloBrandsCatalog.Controllers;

public class HomeController : Controller
{
    public IActionResult Index(string? category = null)
    {
        // STORE SETTINGS - EDIT HERE
        var settings = new StoreSettings
        {
            StoreName = "Hatzafon Brands",
            StoreDescription = "🚚 משלוח ארצי מהיר (עד 3 ימים) | 💸 מזומן לשליח | 🏠 עד פתח הבית",
            LogoText = "H",
            LogoColor = "#e9e5dc",
            BannerImage = "https://i.ibb.co/Kp6CGHrt/Untitled-design.png",
            WhatsappNumber = "972557129098",
            InstagramHandle = "@hatzafon_brands"  // Add your Instagram handle here
        };

        // CATEGORIES - EDIT HERE
        var categories = new List<Category>
        {
            new() { Id = "winter", Name = "חליפות חורף" },
            new() { Id = "shirts", Name = "חולצות" },
            new() { Id = "shoes", Name = "נעלים" },
            new() { Id = "pants", Name = "גינסים" }
            
          //  new() { Id = "tracksuits", Name = "חליפות קיץ" }
        };

        // PRODUCTS - EDIT HERE
        var products = new List<Product>
        {
new() { Id = 1, Name = "Philipp Plein", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/LD2sB6Qm/photo-95-2026-02-11-04-32-33.jpg", Category = "shirts" },
new() { Id = 2, Name = "Philipp Plein", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/S4n20ndF/photo-94-2026-02-11-04-32-33.jpg", Category = "shirts" },
new() { Id = 3, Name = "Philipp Plein", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/s9BPxC6r/photo-91-2026-02-11-04-32-33.jpg", Category = "shirts" },
new() { Id = 4, Name = "Philipp Plein", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/6ct5qZZ6/photo-90-2026-02-11-04-32-33.jpg", Category = "shirts" },
new() { Id = 5, Name = "MONCLER", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/B2k96qn8/photo-88-2026-02-11-04-32-33.jpg", Category = "shirts" },
new() { Id = 6, Name = "Louis Vuitton", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/5x9hWYP7/photo-87-2026-02-11-04-32-33.jpg", Category = "shirts" },
new() { Id = 7, Name = "FENDI", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/WvDVrN4h/photo-86-2026-02-11-04-32-33.jpg", Category = "shirts" },
new() { Id = 8, Name = "Louis Vuitton", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/N63Kz2nD/photo-84-2026-02-11-04-32-33.jpg", Category = "shirts" },
new() { Id = 9, Name = "DIESEL", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/sJ1Zbqp2/photo-83-2026-02-11-04-32-33.jpg", Category = "shirts" },
new() { Id = 10, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/WvpsM45K/photo-72-2026-02-11-04-32-33.jpg", Category = "shirts" },

new() { Id = 11, Name = "Lacoste", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/qL38TykN/photo-61-2026-02-11-04-32-33.jpg", Category = "shirts" },
new() { Id = 12, Name = "Lacoste", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/kgLfnmgJ/photo-53-2026-02-11-04-32-33.jpg", Category = "shirts" },
new() { Id = 13, Name = "Lacoste", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/RTFzLk1V/photo-52-2026-02-11-04-32-33.jpg", Category = "shirts" },
new() { Id = 14, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/LDpJ2LkV/photo-51-2026-02-11-04-32-33.jpg", Category = "shirts" },
new() { Id = 15, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/sJVHQ91Q/photo-50-2026-02-11-04-32-33.jpg", Category = "shirts" },
new() { Id = 16, Name = "Lacoste", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/PZNzHB5C/photo-42-2026-02-11-04-32-33.jpg", Category = "shirts" },
new() { Id = 17, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/wkWwn3Z/photo-41-2026-02-11-04-32-33.jpg", Category = "shirts" },
new() { Id = 18, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/2YHwyKr2/photo-39-2026-02-11-04-32-33.jpg", Category = "shirts" },
new() { Id = 19, Name = "Fred Perry", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/pjr2wkCr/photo-34-2026-02-11-04-32-33.jpg", Category = "shirts" },
new() { Id = 20, Name = "Fred Perry", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/GfKnFSq0/photo-32-2026-02-11-04-32-33.jpg", Category = "shirts" },

new() { Id = 21, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/XZZtwX8M/photo-27-2026-02-11-04-32-33.jpg", Category = "shirts" },
new() { Id = 22, Name = "Fred Perry", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/KxRX8rJL/photo-26-2026-02-11-04-32-33.jpg", Category = "shirts" },
new() { Id = 23, Name = "Fred Perry", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/Bh188X4/photo-24-2026-02-11-04-32-33.jpg", Category = "shirts" },
new() { Id = 24, Name = "Fred Perry", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/NdmJ3Wct/photo-23-2026-02-11-04-32-33.jpg", Category = "shirts" },
new() { Id = 25, Name = "Fred Perry", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/PsRFtjYM/photo-21-2026-02-11-04-32-33.jpg", Category = "shirts" },
new() { Id = 26, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/hFdZ5bP1/photo-20-2026-02-11-04-32-33.jpg", Category = "shirts" },
new() { Id = 27, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/4ZC91c3j/photo-18-2026-02-11-04-32-33.jpg", Category = "shirts" },
new() { Id = 28, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/5h4btf4K/photo-15-2026-02-11-04-32-33.jpg", Category = "shirts" },
new() { Id = 29, Name = "Fred Perry", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/pvQxnJtZ/photo-6-2026-02-11-04-32-33.jpg", Category = "shirts" },
new() { Id = 30, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/PZKJJRq3/photo-5-2026-02-11-04-32-33.jpg", Category = "shirts" },

new() { Id = 31, Name = "FENDI", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/HLxbSGLV/photo-3-2026-02-11-04-32-33.jpg", Category = "shirts" },
new() { Id = 32, Name = "DIESEL", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/39n1KYNX/photo-2-2026-02-11-04-32-33.jpg", Category = "shirts" },
new() { Id = 33, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/1tnKRzf1/photo-46-2026-02-11-04-33-44.jpg", Category = "shirts" },
new() { Id = 34, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/Csw0kB2J/photo-45-2026-02-11-04-33-44.jpg", Category = "shirts" },
new() { Id = 35, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/3qfF12k/photo-39-2026-02-11-04-33-44.jpg", Category = "shirts" },
new() { Id = 36, Name = "Prada", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/jkGbGXzd/photo-30-2026-02-11-04-33-44.jpg", Category = "shirts" },
new() { Id = 37, Name = "BALMAIN", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/rKfKZhKW/photo-20-2026-02-11-04-33-44.jpg", Category = "shirts" },
new() { Id = 38, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/93bqpF84/photo-17-2026-02-11-04-33-44.jpg", Category = "shirts" },
new() { Id = 39, Name = "Louis Vuitton", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/nsybTfdJ/photo-16-2026-02-11-04-33-44.jpg", Category = "shirts" },
new() { Id = 40, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/xtM0WwPv/photo-14-2026-02-11-04-33-44.jpg", Category = "shirts" },

new() { Id = 41, Name = "D&G", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/d4b9nQtx/photo-13-2026-02-11-04-33-44.jpg", Category = "shirts" },
new() { Id = 42, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/1G1Gsh5S/photo-12-2026-02-11-04-33-44.jpg", Category = "shirts" },
new() { Id = 43, Name = "D&G", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/zV0QbrKf/photo-11-2026-02-11-04-33-44.jpg", Category = "shirts" },
new() { Id = 44, Name = "DIESEL", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/sdjWpq8L/photo-10-2026-02-11-04-33-44.jpg", Category = "shirts" },
new() { Id = 45, Name = "DIESEL", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/XrZK8PMs/photo-8-2026-02-11-04-33-44.jpg", Category = "shirts" },
new() { Id = 46, Name = "DIESEL", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/Mxdhs9b3/photo-6-2026-02-11-04-33-44.jpg", Category = "shirts" },
new() { Id = 47, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/XrmMgKTC/photo-5-2026-02-11-04-33-44.jpg", Category = "shirts" },
new() { Id = 48, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/fV7ZMnDD/photo-3-2026-02-11-04-33-44.jpg", Category = "shirts" },
new() { Id = 49, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/S4td7zmP/photo-2-2026-02-11-04-33-44.jpg", Category = "shirts" },
new() { Id = 50, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/j9WbyCh5/photo-1-2026-02-11-04-33-44.jpg", Category = "shirts" },


new() { Id = 51, Name = "DSQUARED", Size = "30-38", Price = 0, Image = "https://i.ibb.co/NdDcXHHP/photo-10-2026-02-12-14-39-20.jpg", Category = "pants" },
new() { Id = 52, Name = "DSQUARED", Size = "30-38", Price = 0, Image = "https://i.ibb.co/cc39J8LZ/photo-11-2026-02-12-14-39-20.jpg", Category = "pants" },
new() { Id = 53, Name = "DSQUARED", Size = "30-38", Price = 0, Image = "https://i.ibb.co/whT8NhVF/photo-12-2026-02-12-14-39-20.jpg", Category = "pants" },
new() { Id = 54, Name = "DSQUARED", Size = "30-38", Price = 0, Image = "https://i.ibb.co/7JpkBTm6/photo-13-2026-02-12-14-39-20.jpg", Category = "pants" },
new() { Id = 55, Name = "DSQUARED", Size = "30-38", Price = 0, Image = "https://i.ibb.co/FkzDFb0V/photo-14-2026-02-12-14-39-20.jpg", Category = "pants" },
new() { Id = 56, Name = "DSQUARED", Size = "30-38", Price = 0, Image = "https://i.ibb.co/8njMdrcq/photo-15-2026-02-12-14-39-20.jpg", Category = "pants" },
new() { Id = 57, Name = "DSQUARED", Size = "30-38", Price = 0, Image = "https://i.ibb.co/mrtjrBHs/photo-16-2026-02-12-14-39-20.jpg", Category = "pants" },
new() { Id = 58, Name = "ami", Size = "31-38", Price = 0, Image = "https://i.ibb.co/4w8NPLTJ/photo-17-2026-02-12-14-39-20.jpg", Category = "pants" },
new() { Id = 59, Name = "Balenciaga", Size = "31-38", Price = 0, Image = "https://i.ibb.co/nq69SjZV/photo-18-2026-02-12-14-39-20.jpg", Category = "pants" },
new() { Id = 60, Name = "DIESEL", Size = "31-38", Price = 0, Image = "https://i.ibb.co/9M42pWm/photo-19-2026-02-12-14-39-20.jpg", Category = "pants" },



new() { Id = 61, Name = "DSQUARED", Size = "30-38", Price = 0, Image = "https://i.ibb.co/vxknQBJ2/photo-9-2026-02-12-14-39-20.jpg", Category = "pants" },

new() { Id = 62, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/5WcRN6wC/photo-6-2026-02-11-04-38-56.jpg", Category = "winter" },
new() { Id = 63, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/mFRv28Hj/photo-7-2026-02-11-04-38-56.jpg", Category = "winter" },
new() { Id = 64, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/sJ5cty57/photo-8-2026-02-11-04-38-56.jpg", Category = "winter" },
new() { Id = 65, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/nskVm1L2/photo-9-2026-02-11-04-38-56.jpg", Category = "winter" },
new() { Id = 66, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/Q7Srphxg/photo-11-2026-02-11-04-38-56.jpg", Category = "winter" },
new() { Id = 67, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/mFR7g6pt/photo-12-2026-02-11-04-38-56.jpg", Category = "winter" },
new() { Id = 68, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/Vc50qbrV/photo-16-2026-02-11-04-38-56.jpg", Category = "winter" },
new() { Id = 69, Name = "Icon", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/k62Rf09P/photo-17-2026-02-11-04-38-56.jpg", Category = "winter" },
new() { Id = 70, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/5dVpFr4/photo-18-2026-02-11-04-38-56.jpg", Category = "winter" },

new() { Id = 71, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/MFWStYW/photo-20-2026-02-11-04-38-56.jpg", Category = "winter" },
new() { Id = 72, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/JFvnRyYk/photo-22-2026-02-11-04-38-56.jpg", Category = "winter" },
new() { Id = 73, Name = "PULL&SHARK", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/chtgXLGw/photo-30-2026-02-11-04-38-56.jpg", Category = "winter" },
new() { Id = 74, Name = "FENDI", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/Wv74bY1K/photo-32-2026-02-11-04-38-56.jpg\n", Category = "winter" },
new() { Id = 75, Name = "FENDI", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/MQJXm3d/photo-34-2026-02-11-04-38-56.jpg\n", Category = "winter" },
new() { Id = 76, Name = "MONCLER", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/t1C1hBP/photo-35-2026-02-11-04-38-56.jpg\n", Category = "winter" },
new() { Id = 77, Name = "MONCLER", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/4ZskVYsK/photo-36-2026-02-11-04-38-56.jpg\n", Category = "winter" },
new() { Id = 78, Name = "MONCLER", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/v4WXmMcp/photo-38-2026-02-11-04-38-56.jpg\n", Category = "winter" },
new() { Id = 79, Name = "GUCCI", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/hxsXnLX5/photo-42-2026-02-11-04-38-56.jpg\n", Category = "winter" },
new() { Id = 80, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/twbtQNTB/photo-44-2026-02-11-04-38-56.jpg\n", Category = "winter" },

new() { Id = 81, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/pBHgHzzF/photo-45-2026-02-11-04-38-56.jpg\n", Category = "winter" },
new() { Id = 82, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/Q7xsQDJs/photo-46-2026-02-11-04-38-56.jpg\n", Category = "winter" },
new() { Id = 83, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/z1r5dGt/photo-51-2026-02-11-04-38-56.jpg\n", Category = "winter" },
new() { Id = 84, Name = "Fred Perry", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/DHCm5GK7/photo-53-2026-02-11-04-38-56.jpg\n", Category = "winter" },
new() { Id = 85, Name = "Fred Perry", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/H83jZSt/photo-55-2026-02-11-04-38-56.jpg\n", Category = "winter" },
new() { Id = 86, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/GQPvw8K8/photo-56-2026-02-11-04-38-56.jpg\n", Category = "winter" },
new() { Id = 87, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/zV0FDJcS/photo-57-2026-02-11-04-38-56.jpg\n", Category = "winter" },
new() { Id = 88, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/KcDwFdnT/photo-62-2026-02-11-04-38-56.jpg\n", Category = "winter" },
new() { Id = 89, Name = "HUGO Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/21QNvKg8/photo-63-2026-02-11-04-38-56.jpg\n", Category = "winter" },
new() { Id = 90, Name = "FENDI", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/MxNy7DD1/photo-66-2026-02-11-04-38-56.jpg\n", Category = "winter" },

new() { Id = 91, Name = "Fred Perry", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/Z1XLtZg5/photo-73-2026-02-11-04-38-56.jpg\n", Category = "winter" },
new() { Id = 92, Name = "Fred Perry", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/KpRm29hG/photo-74-2026-02-11-04-38-56.jpg\n", Category = "winter" },
new() { Id = 93, Name = "Fred Perry", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/fGphcFd7/photo-75-2026-02-11-04-38-56.jpg\n", Category = "winter" },
new() { Id = 94, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/WNc4PPtd/photo-80-2026-02-11-04-38-56.jpg\n", Category = "winter" },
new() { Id = 95, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/cXVGKXv2/photo-1-2026-02-11-04-38-56.jpg\n", Category = "winter" },
new() { Id = 96, Name = "Boss", Size = "Xs-3xl", Price = 0, Image = "https://i.ibb.co/qLNKS6kn/photo-2-2026-02-11-04-38-56.jpg\n", Category = "winter" },

new() { Id = 97, Name = "DIESEL", Size = "40-45", Price = 0, Image = "https://i.ibb.co/9HyrLwPN/photo-23-2026-02-12-15-57-23.jpg\n", Category = "shoes" },
new() { Id = 98, Name = "DIESEL", Size = "40-45", Price = 0, Image = "https://i.ibb.co/gZ1P4Th5/photo-24-2026-02-12-15-57-23.jpg\n", Category = "shoes" },
new() { Id = 99, Name = "DIESEL", Size = "40-45", Price = 0, Image = "https://i.ibb.co/pv2vjnRw/photo-25-2026-02-12-15-57-23.jpg", Category = "shoes" },
new() { Id = 100, Name = "DIESEL", Size = "40-45", Price = 0, Image = "https://i.ibb.co/JRmPtJY1/photo-26-2026-02-12-15-57-23.jpg\n", Category = "shoes" },
new() { Id = 101, Name = "DIESEL", Size = "40-45", Price = 0, Image = "https://i.ibb.co/zT2r0VQD/photo-27-2026-02-12-15-57-23.jpg\n", Category = "shoes" },
new() { Id = 102, Name = "DIESEL", Size = "40-45", Price = 0, Image = "https://i.ibb.co/LD6gmkDC/photo-28-2026-02-12-15-57-23.jpg\n", Category = "shoes" },
new() { Id = 103, Name = "Boss", Size = "40-45", Price = 0, Image = "https://i.ibb.co/5W7TJZRs/photo-29-2026-02-12-15-57-23.jpg\n", Category = "shoes" },
new() { Id = 104, Name = "FENDI", Size = "40-45", Price = 0, Image = "https://i.ibb.co/dstqHDkS/photo-1-2026-02-12-15-57-23.jpg\n", Category = "shoes" },
new() { Id = 105, Name = "FENDI", Size = "40-45", Price = 0, Image = "https://i.ibb.co/kg307Y6j/photo-2-2026-02-12-15-57-23.jpg\n", Category = "shoes" },
new() { Id = 106, Name = "FENDI", Size = "40-45", Price = 0, Image = "https://i.ibb.co/1YJL6HnJ/photo-3-2026-02-12-15-57-23.jpg\n", Category = "shoes" },
new() { Id = 107, Name = "FENDI", Size = "40-45", Price = 0, Image = "https://i.ibb.co/NnKhDDKV/photo-5-2026-02-12-15-57-23.jpg\n", Category = "shoes" },
new() { Id = 108, Name = "FENDI", Size = "40-45", Price = 0, Image = "https://i.ibb.co/kgsMJZSr/photo-8-2026-02-12-15-57-23.jpg\n", Category = "shoes" },
new() { Id = 109, Name = "FENDI", Size = "40-45", Price = 0, Image = "https://i.ibb.co/8nk2KK2H/photo-9-2026-02-12-15-57-23.jpg\n", Category = "shoes" },
new() { Id = 110, Name = "Boss", Size = "40-45", Price = 0, Image = "https://i.ibb.co/dsMpF3QC/photo-10-2026-02-12-15-57-23.jpg\n", Category = "shoes" },
new() { Id = 111, Name = "Boss", Size = "40-45", Price = 0, Image = "https://i.ibb.co/0jRgH1HD/photo-11-2026-02-12-15-57-23.jpg\n", Category = "shoes" },
new() { Id = 112, Name = "Boss", Size = "40-45", Price = 0, Image = "https://i.ibb.co/XxmFQY7G/photo-12-2026-02-12-15-57-23.jpg\n", Category = "shoes" },
new() { Id = 113, Name = "Boss", Size = "40-45", Price = 0, Image = "https://i.ibb.co/xqh88573/photo-13-2026-02-12-15-57-23.jpg\n", Category = "shoes" },
new() { Id = 114, Name = "Boss", Size = "40-45", Price = 0, Image = "https://i.ibb.co/NdMrf4FY/photo-14-2026-02-12-15-57-23.jpg\n", Category = "shoes" },
new() { Id = 115, Name = "Boss", Size = "40-45", Price = 0, Image = "https://i.ibb.co/LXqHkzMS/photo-15-2026-02-12-15-57-23.jpg\n", Category = "shoes" },
new() { Id = 116, Name = "Boss", Size = "40-45", Price = 0, Image = "https://i.ibb.co/5xRkScbj/photo-16-2026-02-12-15-57-23.jpg\n", Category = "shoes" },
new() { Id = 117, Name = "DSQUARED", Size = "40-45", Price = 0, Image = "https://i.ibb.co/9HL9y0Fh/photo-18-2026-02-12-15-57-23.jpg\n", Category = "shoes" },
new() { Id = 118, Name = "DSQUARED", Size = "40-45", Price = 0, Image = "https://i.ibb.co/bRzpXYjF/photo-19-2026-02-12-15-57-23.jpg\n", Category = "shoes" },
new() { Id = 119, Name = "D&G", Size = "40-45", Price = 0, Image = "https://i.ibb.co/6Rkr223Q/photo-21-2026-02-12-15-57-23.jpg\n", Category = "shoes" },
new() { Id = 120, Name = "D&G", Size = "40-45", Price = 0, Image = "https://i.ibb.co/pjVH9FV4/photo-22-2026-02-12-15-57-23.jpg\n", Category = "shoes" },

        };

        // Set default category
        category ??= categories.FirstOrDefault()?.Id ?? "all";

        // Filter products
        var filteredProducts = category == "all"
            ? products
            : products.Where(p => p.Category == category).ToList();

        // Pass data to view
        ViewData["Settings"] = settings;
        ViewData["Categories"] = categories;
        ViewData["ActiveCategory"] = category;
        ViewData["ProductCount"] = filteredProducts.Count;

        return View(filteredProducts);
    }
}
