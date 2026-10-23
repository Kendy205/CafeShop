import base64
import zlib
import urllib.request
import ssl
import json
import os

mermaid_code = """erDiagram
    users ||--o{ user_roles : ""
    roles ||--o{ user_roles : ""
    roles ||--o{ role_permissions : ""
    permissions ||--o{ role_permissions : ""
    users ||--o{ addresses : ""

    users ||--o{ carts : ""
    carts ||--o{ cart_items : ""
    products ||--o{ cart_items : ""
    sizes ||--o{ cart_items : ""
    cart_items ||--o{ cart_item_toppings : ""
    toppings ||--o{ cart_item_toppings : ""

    users ||--o{ orders : ""
    addresses ||--o{ orders : ""
    vouchers ||--o{ orders : ""
    orders ||--o{ order_details : ""
    products ||--o{ order_details : ""
    sizes ||--o{ order_details : ""
    order_details ||--o{ order_detail_toppings : ""
    toppings ||--o{ order_detail_toppings : ""

    orders ||--o{ payments : ""
    orders ||--o{ order_status_histories : ""
    users ||--o{ order_status_histories : ""

    users ||--o{ user_vouchers : ""
    vouchers ||--o{ user_vouchers : ""

    categories ||--o{ products : ""
    products ||--o{ product_sizes : ""
    sizes ||--o{ product_sizes : ""
    products ||--o{ product_toppings : ""
    toppings ||--o{ product_toppings : ""

    products ||--o{ feedbacks : ""
    users ||--o{ feedbacks : ""
    order_details ||--o{ feedbacks : ""

    users {
        int UserId PK
        varchar Username
        varchar PasswordHash
        varchar FullName
        varchar PhoneNumber
        varchar Email
        boolean IsActive
        datetime CreatedAt
    }

    roles {
        int RoleId PK
        varchar Name
        varchar Description
    }

    user_roles {
        int UserId PK_FK
        int RoleId PK_FK
    }

    permissions {
        int PermissionId PK
        varchar Code
        varchar Module
    }

    role_permissions {
        int RoleId PK_FK
        int PermissionId PK_FK
    }

    addresses {
        int AddressId PK
        int UserId FK
        varchar RecipientName
        varchar Phone
        varchar FullAddress
        double Latitude
        double Longitude
    }

    categories {
        int CategoryId PK
        varchar Name
        varchar Description
    }

    products {
        int ProductId PK
        int CategoryId FK
        varchar Name
        decimal BasePrice
        int StockQuantity
        boolean IsAvailable
    }

    sizes {
        int SizeId PK
        varchar Name
    }

    product_sizes {
        int ProductId PK_FK
        int SizeId PK_FK
        decimal Price
        int StockQuantity
    }

    toppings {
        int ToppingId PK
        varchar Name
        decimal Price
        int StockQuantity
        boolean IsAvailable
    }

    product_toppings {
        int ProductId PK_FK
        int ToppingId PK_FK
    }

    carts {
        int CartId PK
        int UserId FK
        varchar Status
    }

    cart_items {
        int CartItemId PK
        int CartId FK
        int ProductId FK
        int SizeId FK
        int Quantity
        decimal UnitPrice
    }

    cart_item_toppings {
        int Id PK
        int CartItemId FK
        int ToppingId FK
        int Quantity
        decimal UnitPrice
    }

    orders {
        int OrderId PK
        int UserId FK
        int AddressId FK
        int VoucherId FK
        datetime OrderDate
        decimal SubTotal
        decimal ShippingFee
        decimal TotalAmount
        varchar PaymentMethod
        varchar CurrentStatus
    }

    order_details {
        int OrderDetailId PK
        int OrderId FK
        int ProductId FK
        int SizeId FK
        int Quantity
        decimal UnitPrice
    }

    order_detail_toppings {
        int Id PK
        int OrderDetailId FK
        int ToppingId FK
        int Quantity
        decimal UnitPrice
    }

    order_status_histories {
        int HistoryId PK
        int OrderId FK
        int ChangedBy FK
        varchar Status
        datetime ChangedAt
    }

    payments {
        int PaymentId PK
        int OrderId FK
        varchar PaymentMethod
        decimal Amount
        varchar PaymentStatus
        datetime PaidAt
    }

    vouchers {
        int VoucherId PK
        varchar Code
        decimal DiscountValue
        decimal MinOrderValue
        datetime StartDate
        datetime EndDate
    }

    user_vouchers {
        int Id PK
        int UserId FK
        int VoucherId FK
        int UsageLimitPerUser
        int UsedCount
    }

    feedbacks {
        int FeedbackId PK
        int ProductId FK
        int UserId FK
        int OrderDetailId FK
        int Rating
        varchar Comment
    }
"""

# Config black and white and large font
full_diagram = f"""%%{{
  init: {{
    'theme': 'base',
    'themeVariables': {{
      'primaryColor': '#ffffff',
      'primaryTextColor': '#000000',
      'primaryBorderColor': '#000000',
      'lineColor': '#000000',
      'secondaryColor': '#f3f4f6',
      'tertiaryColor': '#ffffff',
      'fontFamily': 'Arial, sans-serif',
      'fontSize': '17px'
    }}
  }}
}}%%
{mermaid_code}
"""

ctx = ssl.create_default_context()
ctx.check_hostname = False
ctx.verify_mode = ssl.CERT_NONE

req_data = json.dumps({
    "diagram_source": full_diagram,
    "diagram_type": "mermaid",
    "output_format": "png"
}).encode('utf-8')

req = urllib.request.Request(
    "https://kroki.io",
    data=req_data,
    headers={
        "Content-Type": "application/json",
        "User-Agent": "Mozilla/5.0"
    }
)

resp = urllib.request.urlopen(req, context=ctx)
png_data = resp.read()

out_path = r"C:\Users\mayti\.gemini\antigravity\brain\1c7351c9-eb70-4366-a872-faa975c8fdcf\erd_cafeshop.png"
with open(out_path, "wb") as f:
    f.write(png_data)

# Also save to current workspace
with open(r"d:\hoc tap\PTPMMNM\BE_2\CafeShop\erd_cafeshop.png", "wb") as f:
    f.write(png_data)

print("Saved PNG successfully to:", out_path)
