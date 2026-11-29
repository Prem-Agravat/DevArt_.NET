# DevArt — Rubric Task Implementation Notes

This single reference guide maps every requirement from the **40-Mark Evaluation Rubric** to the exact files, classes, methods, and database tables implemented in **DevArt**, along with how to demonstrate each item.

---

## Rubric Overview

| # | Rubric Criteria | Marks | Where Implemented |
|---|---|---|---|
| 1 | **Implementation of Layouts** | 20 Marks | `Site.Master`, `Admin/Admin.Master`, `Content/*.css`, all storefront & admin `.aspx` pages |
| 2 | **Database Connectivity** | 10 Marks | `Web.config`, `App_Data/Database1.mdf`, `Models/DbHelper.cs`, `Models/AppData.cs`, `App_Data/SeedData.sql` |
| 3 | **OOP Concepts & Collection Implementation** | 5 Marks | `Models/Catalog.cs`, `Models/Person.cs`, `Models/UserAccount.cs`, `Models/CartService.cs` |
| 4 | **State Management** | 5 Marks | `CartService.cs`, `Default.aspx.cs`, `Shipping.aspx.cs`, `Site.Master.cs`, `Collection.aspx.cs` |

---

## 1. Implementation of Layouts (20 Marks)

**Goal:** Implement all wireframe components cleanly using Master Pages, consistent styling, and responsive layouts.

### Master Pages & Shared Chrome
* **`Site.Master` / `Site.Master.cs`**:
  * Top navigation bar (`Home`, `Categories`, `Our Collection`, `Offers`, `About`), live search bar (`txtSearch` with `autocomplete="new-password"`), Wishlist & Cart count badges (`litWishCount`, `litCartCount`), and `Login / Register` modal trigger.
  * Built-in multi-tab Auth Modal (`panelLogin`, `panelRegister`, `panelForgot`, `panelOtp`, `panelReset`) using `ViewState["ModalOpenPanel"]`.
  * Footer with quick links (`About.aspx`, `Contact.aspx`, `MyOrders.aspx`).
* **`Admin/Admin.Master` / `Admin/Admin.Master.cs`**:
  * Top bar with `Customers` shortcut and sidebar navigation (`Dashboard`, `Inventory`, `Orders`, `Offers`, `Back To Website`).

### Customer Storefront Pages
* `Default.aspx`: Hero banner, featured categories, best-selling products, newsletter signup.
* `Categories.aspx` & `Collection.aspx`: Category chips, keyword search (`?q=`), sorting (`priceasc`, `pricedesc`, `rating`), product cards.
* `ProductDetail.aspx`: Product image, price, stock indicator, quantity validation, Add to Cart, Wishlist, and customer reviews + review submission form.
* `Cart.aspx` → `Shipping.aspx` → `Payment.aspx`: Full 3-step checkout flow with promo code calculation, address selector, and order confirmation modal.
* `Profile.aspx`, `MyOrders.aspx`, `Wishlist.aspx`, `Address.aspx`: Customer account dashboard, order history with status filter, saved wishlist, and address management.
* `Login.aspx`, `Register.aspx`, `ForgotPassword.aspx`, `VerifyOtp.aspx`, `ResetPassword.aspx`: Standalone auth & 3-step OTP password recovery pages.
* `About.aspx` & `Contact.aspx`: Brand info and validated contact enquiry form.

### Admin Portal Pages
* `Admin/Login.aspx`: Staff sign-in.
* `Admin/Dashboard.aspx`: Sales KPIs, recent orders, low-stock alerts.
* `Admin/Inventory.aspx`: Product listing, category chips, Add/Edit/Delete product modal.
* `Admin/Orders.aspx`: Order list with status filter and one-click fulfilment progression (`Pending` → `Out for Delivery` → `In Transit` → `Delivered`).
* `Admin/Customers.aspx`: Customer directory with search, order counts, and delete confirmation modal.
* `Admin/Offers.aspx`: Promo code management (Percentage, Flat, Free Shipping) with active toggle and Add/Edit/Delete modal.

### CSS Cache-Busting
* All page stylesheets in `Content/` are imported through `Content/Site.css` and linked in both Master Pages with `?v=3` so browser cache updates cleanly.

---

## 2. Database Connectivity (10 Marks)

**Goal:** Connect the ASP.NET application to SQL Server LocalDB (`App_Data\Database1.mdf`) with working CRUD operations across tables.

### Connection Setup
* **`Web.config`**: Defines the `DevArtDB` connection string pointing to `|DataDirectory|\Database1.mdf`.
* **`Models/DbHelper.cs`**: Implements all database operations using the **7-step ADO.NET pattern** (`SqlConnection`, `SqlCommand`, parameterized queries, `SqlDataReader`, `SqlTransaction`):
  1. Take the connection string (`connectionString`).
  2. Create `SqlConnection con = new SqlConnection(connectionString);`.
  3. Create `SqlCommand cmd = new SqlCommand(query, con);` with `@Parameters`.
  4. Open the connection (`con.Open();`).
  5. Execute (`ExecuteReader()`, `ExecuteNonQuery()`, or `ExecuteScalar()`).
  6. Close the connection (`con.Close();`).
  7. Return the result / display message.
* **`Models/AppData.cs`**: Acts as the data facade delegating all user, product, review, offer, order, address, and dashboard calls to `DbHelper`.

### Database Tables (`App_Data\Database1.mdf`)
1. `Users` — Customer accounts (`UserId`, `Name`, `Email`, `PasswordHash`, `Phone`, `CreatedAt`)
2. `Admins` — Admin staff credentials (`AdminId`, `Name`, `Email`, `PasswordHash`)
3. `Categories` — Product categories (`CategoryId`, `Name`, `Description`, `Image`)
4. `Products` — Catalog items (`ProductId`, `CategoryId`, `Name`, `Description`, `Price`, `Stock`, `Image`, `Rating`, `IsAvailable`)
5. `Offers` — Discount codes (`OfferId`, `Code`, `Title`, `Description`, `DiscountType`, `DiscountValue`, `MinAmount`, `StartDate`, `EndDate`, `IsActive`)
6. `Addresses` — Saved shipping addresses (`AddressId`, `UserId`, `FullName`, `Phone`, `AddressLine`, `City`, `State`, `Pincode`, `IsDefault`)
7. `Orders` — Order headers (`OrderId`, `UserId`, `AddressId`, `OfferId`, `OrderDate`, `Subtotal`, `Discount`, `DeliveryCharge`, `TotalAmount`, `Status`)
8. `OrderItems` — Order line items (`OrderItemId`, `OrderId`, `ProductId`, `Quantity`, `Price`, computed `Subtotal`)
9. `Payments` — Payment records (`PaymentId`, `OrderId`, `PaymentMethod`, `Amount`, `PaymentDate`, `Status`)
10. `Reviews` — Product reviews (`ReviewId`, `UserId`, `ProductId`, `Rating`, `Comment`, `CreatedAt`)

### Key Database Operations Implemented
* **Registration & Login:** `DbHelper.AddUser`, `DbHelper.FindUser`, `DbHelper.EmailExists`, `DbHelper.AdminExists`.
* **Password Management:** `DbHelper.UpdatePassword` called from `Profile.aspx.cs`, `ResetPassword.aspx.cs`, and `Site.Master.cs`.
* **Catalog & Search:** `DbHelper.GetAllProducts`, `DbHelper.SearchProducts`, `DbHelper.AddProduct`, `DbHelper.UpdateProduct`, `DbHelper.DeleteProduct`.
* **Atomic Checkout (`DbHelper.PlaceOrder`):** Uses `SqlTransaction` to insert into `Orders`, `OrderItems`, and `Payments`, and decrement `Products.Stock` together (rolls back on any error).
* **Order Hydration:** `DbHelper.GetAllOrders()` and `DbHelper.GetOrdersForUser()` populate `Order.Lines` from `OrderItems` joined with `Products`.
* **Seed Data:** `App_Data/SeedData.sql` populates categories, products, offers, demo users, admin, addresses, orders, and reviews.

### Security & SMTP Configuration (`.env`)
* **`.env`** (ignored in `.gitignore`, never pushed to GitHub) stores `SMTP_HOST`, `SMTP_PORT`, `SMTP_USERNAME`, `SMTP_PASSWORD`, `SMTP_FROM`, `SMTP_ENABLE_SSL`, `ADMIN_EMAIL`, and `ADMIN_PASSWORD`.
* **`.env.example`** provides a safe template for GitHub.
* **`Models/EnvConfig.cs`** loads `.env` values at runtime with `Web.config` fallback.
* **`Models/EmailService.cs`** sends 4-digit OTP reset emails via `SmtpClient` using `EnvConfig`.

---

## 3. OOP Concepts & Collection Implementation (5 Marks)

**Goal:** Effectively apply Abstraction, Inheritance, Encapsulation, Polymorphism, and Generic Collections.

### Abstraction & Inheritance
* **`CatalogItem`** (`Models/Catalog.cs`): Abstract base class with `Id`, `Name`, and `public abstract string Badge { get; }`.
  * Inherited by **`Product`** (overrides `Badge` → `"New Collection"` or `Category`).
  * Inherited by abstract **`Offer`** (overrides `Badge` → `Kicker`, defines `abstract decimal CalculateDiscount(decimal subTotal)` and `abstract string DiscountLabel`).
* **`Person`** (`Models/Person.cs`): Abstract base class with encapsulated `_fullName` property, `abstract string Role`, and `virtual string GetDisplayName()`.
  * Inherited by **`UserAccount`** (`Models/UserAccount.cs`) — overrides `Role` (`"Customer"`) and `GetDisplayName()` (appends age).
  * Inherited by sealed **`Enquiry`** (`Models/UserAccount.cs`) — overrides `Role` (`"Visitor"`).

### Runtime Polymorphism
* **`Offer.CalculateDiscount(decimal subTotal)`** is overridden by three concrete subclasses:
  * `PercentageOffer`: calculates percentage off `subTotal`.
  * `FlatOffer`: deducts fixed rupee `Amount` capped at `subTotal`.
  * `FreeShippingOffer`: waives `ShippingFee` when minimum spend is met.
* `CartService.Discount` and `AppData.GetDiscountAmount(...)` call `offer.CalculateDiscount(subTotal)` polymorphically without `if/else` type switching.

### Collections
* `List<Product>`, `List<Order>`, `List<CartItem>`, `List<Address>`, `List<Review>`, `List<Offer>`
* `IEnumerable<T>` with LINQ filtering/sorting in `AppData`, `Collection.aspx.cs`, `Admin/Orders.aspx.cs`, and `Admin/Customers.aspx.cs`.
* `Dictionary<int, Order>` in `DbHelper.GetAllOrders()` and `DbHelper.GetOrdersForUser()` for fast order-to-line-item mapping.

---

## 4. State Management (5 Marks)

**Goal:** Use appropriate ASP.NET state management techniques cleanly and efficiently.

| Mechanism | Where Used | Purpose |
|---|---|---|
| **Session** | `CartService.cs`, `Login.aspx.cs`, `Site.Master.cs`, `Admin/Login.aspx.cs`, `ForgotPassword.aspx.cs` | Stores `CurrentUser`, `CartItems`, `Wishlist`, `PromoCode`, `ShipToAddress`, `LastOrderNumber`, `AdminSession`, `ResetEmail`, `ResetOtp`, `OtpVerified`, `AuthFlash`. |
| **Application** | `Default.aspx.cs` | Stores shared `NewsletterSubscribers` list across all users with `Application.Lock()` / `Application.UnLock()` for thread safety. |
| **ViewState** | `Shipping.aspx.cs`, `Site.Master.cs` | Preserves `ViewState["SelectedAddressId"]` and `ViewState["ModalOpenPanel"]` across postbacks. |
| **QueryString** | `Collection.aspx.cs`, `ProductDetail.aspx.cs`, `Address.aspx.cs`, `Admin/Inventory.aspx.cs` | Passes `category`, `q`, `sort`, `id`, `editId`, `action`, and `returnUrl` in URLs. |

---

## Quick Verification & Demo Guide

1. **Build:** Project compiles cleanly with MSBuild (`DevArt.csproj` → `bin\DevArt.dll`, 0 errors).
2. **Customer Demo Account:** `parth@devart.in` / `Devart@123`
3. **Admin Demo Account:** `admin@devart.com` / `Admin@123` (via `Admin/Login.aspx`)
4. **Demo Flow for Examiner:**
   * **Layouts:** Show `Default.aspx` → `Collection.aspx` (filter & sort) → `ProductDetail.aspx`.
   * **OOP & State:** Add items to Cart (`Session`), apply promo code `ARTISAN20` vs `WELCOME15` vs `FREESHIP150` (polymorphic `Offer.CalculateDiscount`), subscribe to newsletter on `Default.aspx` (`Application` state).
   * **Database:** Complete checkout on `Shipping.aspx` → `Payment.aspx`, then show the new order in `MyOrders.aspx` and `Admin/Orders.aspx` (and show `DbHelper.cs` 7-step ADO.NET code + `Database1.mdf` tables).

