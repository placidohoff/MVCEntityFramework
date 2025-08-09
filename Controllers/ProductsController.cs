using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EFDbFirstApporachExample.Models;

namespace EFDbFirstApporachExample.Controllers
{
    public class ProductsController : Controller
    {


        // GET: Products
        public ActionResult Index(string search = "", string SortColumn = "ProductName", string IconClass="fa-sort-desc", int PageNo = 1)
        {
            EFDBFirstDatabaseEntities db = new EFDBFirstDatabaseEntities();

            //Conditional Display of items based on condition(s):
            //List<Product> products = db.Products.Where(item => item.CategoryID == 1 && item.Price >= 50000).ToList();
            ViewBag.search = search;
            List<Product> products = db.Products.Where(item => item.ProductName.Contains(search)).ToList();

            /* Sorting Logic */
            ViewBag.SortColumn = SortColumn;
            ViewBag.IconClass = IconClass;
           
            //Each table header sort display
            if(ViewBag.SortColumn == "ProductID")
            {
                if(ViewBag.IconClass == "fa-sort-asc")
                {
                    products = products.OrderBy(item => item.ProductID).ToList();
                }
                else
                {
                    products = products.OrderByDescending(item => item.ProductID).ToList();
                }
            }

            else if (ViewBag.SortColumn == "ProductName")
            {
                if (ViewBag.IconClass == "fa-sort-asc")
                {
                    products = products.OrderBy(item => item.ProductName).ToList();
                }
                else
                {
                    products = products.OrderByDescending(item => item.ProductName).ToList();
                }
            }

            else if (ViewBag.SortColumn == "Price")
            {
                if (ViewBag.IconClass == "fa-sort-asc")
                {
                    products = products.OrderBy(item => item.Price).ToList();
                }
                else
                {
                    products = products.OrderByDescending(item => item.Price).ToList();
                }
            }

            else if (ViewBag.SortColumn == "DateOfPurchase")
            {
                if (ViewBag.IconClass == "fa-sort-asc")
                {
                    products = products.OrderBy(item => item.DateOfPurchase).ToList();
                }
                else
                {
                    products = products.OrderByDescending(item => item.DateOfPurchase).ToList();
                }
            }

            else if (ViewBag.SortColumn == "AvailabilityStatus")
            {
                if (ViewBag.IconClass == "fa-sort-asc")
                {
                    products = products.OrderBy(item => item.AvailabilityStatus).ToList();
                }
                else
                {
                    products = products.OrderByDescending(item => item.AvailabilityStatus).ToList();
                }
            }

            else if (ViewBag.SortColumn == "CategoryID")
            {
                if (ViewBag.IconClass == "fa-sort-asc")
                {
                    products = products.OrderBy(item => item.CategoryID).ToList();
                }
                else
                {
                    products = products.OrderByDescending(item => item.CategoryID).ToList();
                }
            }

            else if (ViewBag.SortColumn == "BrandID")
            {
                if (ViewBag.IconClass == "fa-sort-asc")
                {
                    products = products.OrderBy(item => item.BrandID).ToList();
                }
                else
                {
                    products = products.OrderByDescending(item => item.BrandID).ToList();
                }
            }

            /* Pagination Logic */
            int numRecordsPerPage = 5;
            int numPages = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(products.Count) / Convert.ToDouble(numRecordsPerPage)));
            //^^Math.Cieling will round up if there is a decimal
            int numRecordsToSkip = (PageNo - 1) * numRecordsPerPage;
            ViewBag.PageNo = PageNo;
            ViewBag.NumPages = numPages;
            products = products.Skip(numRecordsToSkip).Take(numRecordsPerPage).ToList();


            return View(products);
        }

        //Get Single Item
        public ActionResult Details(long id)
        {
            EFDBFirstDatabaseEntities db = new EFDBFirstDatabaseEntities();
            Product p = db.Products.Where(item => item.ProductID == id).FirstOrDefault();
            return View(p);

        }

        [HttpPost]
        public ActionResult Create(Product p)
        {
            EFDBFirstDatabaseEntities db = new EFDBFirstDatabaseEntities();

            /* Save Uploaded photo logic:
             * Form doing the submit must have 'enctype="multipart/form-data"'>
             */
            if (Request.Files.Count >= 1)
            {
                var file = Request.Files[0];
                var imgBytes = new Byte[file.ContentLength];
                file.InputStream.Read(imgBytes, 0, file.ContentLength);
                var base64String = Convert.ToBase64String(imgBytes, 0, imgBytes.Length);
                p.Photo = base64String;
            }

            db.Products.Add(p);
            db.SaveChanges();
            return RedirectToAction("Index", "Products");
        }
        
        public ActionResult Create()
        {
            EFDBFirstDatabaseEntities db = new EFDBFirstDatabaseEntities();
            ViewBag.Categories = db.Categories.ToList();
            ViewBag.Brands = db.Brands.ToList();

            //ViewBag doesn't need to be explicitly passed into the View. The framework knows
            return View();
        }
        
        public ActionResult Edit(long id)
        {
            EFDBFirstDatabaseEntities db = new EFDBFirstDatabaseEntities();
            Product existingProduct = db.Products.Where(item => item.ProductID == id).FirstOrDefault();
            ViewBag.Categories = db.Categories.ToList();
            ViewBag.Brands = db.Brands.ToList();

            //ViewBag doesn't need to be explicitly passed into the View. The framework knows
            return View(existingProduct);
        }

        /* Note: Even though we pass only the ID to the endpoint, the recieving param is the
         * Product p. Notice how the GET is long id, this is because we are only matching and sending one
         * while with edit, we want access to the entire product within the controller.
         * 
         */
        [HttpPost]
        public ActionResult Edit(Product p)
        {
            EFDBFirstDatabaseEntities db = new EFDBFirstDatabaseEntities();
            Product existingProduct = db.Products.Where(item => item.ProductID == p.ProductID).FirstOrDefault();

            //Assign new values for the Product with the matching ID.
            existingProduct.ProductName = p.ProductName;
            existingProduct.Price = p.Price;
            existingProduct.DateOfPurchase = p.DateOfPurchase;
            existingProduct.CategoryID = p.CategoryID;
            existingProduct.BrandID = p.BrandID;
            existingProduct.AvailabilityStatus = p.AvailabilityStatus;
            existingProduct.Active = p.Active;
            db.SaveChanges();

            return RedirectToAction("Index", "Products");
        }

        
        public ActionResult Delete(long id)
        {
            EFDBFirstDatabaseEntities db = new EFDBFirstDatabaseEntities();
            Product existingProduct = db.Products.Where(item => item.ProductID == id).FirstOrDefault();

            return View(existingProduct);
        }
        
        [HttpPost]
        public ActionResult Delete(long id, Product p)
        {
            EFDBFirstDatabaseEntities db = new EFDBFirstDatabaseEntities();
            Product existingProduct = db.Products.Where(item => item.ProductID == id).FirstOrDefault();
            db.Products.Remove(existingProduct);
            db.SaveChanges();

            return RedirectToAction("Index", "Products");
        }
    }
}