import os

# Sơ đồ ERD 23 bảng: bố cục dạng lưới 4 cột x 6 hàng cân đối, lấp đầy không gian, không bị khoảng trống mênh mông
# Kích thước canvas: 2200 x 1400 px
# Font chữ: Title 20px, Thuộc tính 16px (to, rõ ràng, đậm nét)
# Màu sắc: Đen trắng hoàn toàn (Black & White)

svg_content = """<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 2200 1420" width="2200" height="1420" style="background:#ffffff; font-family:Arial, sans-serif;">
  <defs>
    <marker id="arrow" viewBox="0 0 10 10" refX="7" refY="5" markerWidth="6" markerHeight="6" orient="auto-start-reverse">
      <path d="M 0 1.5 L 8 5 L 0 8.5 z" fill="#000000" />
    </marker>
    <marker id="crow" viewBox="0 0 12 12" refX="10" refY="6" markerWidth="8" markerHeight="8" orient="auto-start-reverse">
      <path d="M 0 1 L 10 6 L 0 11 M 10 1 L 10 11" stroke="#000000" stroke-width="1.8" fill="none" />
    </marker>
  </defs>

  <style>
    .tbl-title { font-size: 19px; font-weight: bold; fill: #000000; text-anchor: middle; }
    .col-pk { font-size: 15px; font-weight: bold; fill: #000000; }
    .col-fk { font-size: 15px; font-style: italic; fill: #000000; }
    .col-txt { font-size: 15px; fill: #000000; }
    .col-tag { font-size: 14px; font-weight: bold; fill: #000000; text-anchor: end; }
    .tbl-box { fill: #ffffff; stroke: #000000; stroke-width: 2.2; }
    .tbl-head { fill: #f0f0f0; stroke: #000000; stroke-width: 2.2; }
    .tbl-line { stroke: #000000; stroke-width: 1.2; }
    .rel-line { stroke: #000000; stroke-width: 2.0; fill: none; }
  </style>

  <!-- ================= ĐƯỜNG LIÊN KẾT (RELATIONSHIPS) ================= -->
  <g class="rel-line">
    <!-- CỘT 1 (USER/ROLE) -> NỘI BỘ -->
    <!-- users -> user_roles -->
    <path d="M 160 310 L 160 360" marker-end="url(#crow)" />
    <!-- roles -> user_roles -->
    <path d="M 320 370 L 270 370" marker-end="url(#crow)" />
    <!-- roles -> role_permissions -->
    <path d="M 440 430 L 440 490" marker-end="url(#crow)" />
    <!-- permissions -> role_permissions -->
    <path d="M 440 680 L 440 610" marker-end="url(#crow)" />
    <!-- users -> addresses -->
    <path d="M 160 310 L 160 800" marker-end="url(#crow)" />

    <!-- CỘT 1 -> CỘT 2 (GIỎ HÀNG) -->
    <!-- users -> carts -->
    <path d="M 270 140 L 610 140" marker-end="url(#crow)" />
    <!-- carts -> cart_items -->
    <path d="M 730 220 L 730 320" marker-end="url(#crow)" />
    <!-- cart_items -> cart_item_toppings -->
    <path d="M 730 540 L 730 630" marker-end="url(#crow)" />

    <!-- CỘT 1 -> CỘT 3 (ĐƠN HÀNG) -->
    <!-- users -> orders -->
    <path d="M 270 200 L 1150 200" marker-end="url(#crow)" />
    <!-- addresses -> orders -->
    <path d="M 270 900 L 1090 900 L 1090 280 L 1150 280" marker-end="url(#crow)" />
    <!-- orders -> order_details -->
    <path d="M 1290 480 L 1290 560" marker-end="url(#crow)" />
    <!-- order_details -> order_detail_toppings -->
    <path d="M 1290 790 L 1290 870" marker-end="url(#crow)" />
    <!-- orders -> order_status_histories -->
    <path d="M 1150 420 L 1100 420 L 1100 1080 L 1150 1080" marker-end="url(#crow)" />
    <!-- users -> order_status_histories -->
    <path d="M 80 310 L 80 1140 L 1150 1140" marker-end="url(#crow)" />

    <!-- CỘT 4 (VOUCHER, PAYMENT, FEEDBACK) -->
    <!-- vouchers -> orders -->
    <path d="M 1700 160 L 1430 160" marker-end="url(#crow)" />
    <!-- vouchers -> user_vouchers -->
    <path d="M 1830 320 L 1830 400" marker-end="url(#crow)" />
    <!-- users -> user_vouchers -->
    <path d="M 270 90 L 1750 90 L 1750 440 L 1700 440" marker-end="url(#crow)" />
    <!-- orders -> payments -->
    <path d="M 1430 250 L 1700 250 L 1700 630 L 1700 650" marker-end="url(#crow)" />
    
    <!-- CỘT 2 DƯỚI: PRODUCTS & MENU -->
    <!-- categories -> products -->
    <path d="M 900 1020 L 870 1020" marker-end="url(#crow)" />
    <!-- products -> product_sizes -->
    <path d="M 610 970 L 510 970" marker-end="url(#crow)" />
    <!-- sizes -> product_sizes -->
    <path d="M 400 1140 L 400 1060" marker-end="url(#crow)" />
    <!-- products -> product_toppings -->
    <path d="M 610 1040 L 530 1040 L 530 1180" marker-end="url(#crow)" />
    <!-- toppings -> product_toppings -->
    <path d="M 280 1200 L 420 1200" marker-end="url(#crow)" />

    <!-- PRODUCTS NỐI SANG GIỎ HÀNG & ĐƠN HÀNG -->
    <!-- products -> cart_items -->
    <path d="M 740 880 L 740 540" marker-end="url(#crow)" />
    <!-- products -> order_details -->
    <path d="M 870 930 L 1050 930 L 1050 670 L 1150 670" marker-end="url(#crow)" />
    <!-- sizes -> cart_items -->
    <path d="M 330 1170 L 300 1170 L 300 440 L 610 440" marker-end="url(#crow)" />
    <!-- sizes -> order_details -->
    <path d="M 470 1170 L 1060 1170 L 1060 720 L 1150 720" marker-end="url(#crow)" />

    <!-- TOPPINGS NỐI SANG CHI TIẾT TOPPING -->
    <!-- toppings -> cart_item_toppings -->
    <path d="M 170 1120 L 170 700 L 610 700" marker-end="url(#crow)" />
    <!-- toppings -> order_detail_toppings -->
    <path d="M 280 1250 L 1080 1250 L 1080 940 L 1150 940" marker-end="url(#crow)" />

    <!-- FEEDBACKS -->
    <!-- products -> feedbacks -->
    <path d="M 870 1050 L 1700 1050" marker-end="url(#crow)" />
    <!-- users -> feedbacks -->
    <path d="M 50 310 L 50 1350 L 1830 1350 L 1830 1240" marker-end="url(#crow)" />
    <!-- order_details -> feedbacks -->
    <path d="M 1430 690 L 1650 690 L 1650 1110 L 1700 1110" marker-end="url(#crow)" />
  </g>

  <!-- ================= BẢNG BIỂU (ENTITIES) ================= -->

  <!-- ===== CỘT 1: USER, ROLES, ADDRESSES ===== -->
  <!-- users -->
  <g transform="translate(60, 60)">
    <rect class="tbl-box" width="210" height="250" rx="4"/>
    <rect class="tbl-head" width="210" height="38" rx="4"/>
    <text class="tbl-title" x="105" y="26">users</text>
    <text class="col-pk" x="12" y="66">UserId</text><text class="col-tag" x="198" y="66">int [PK]</text>
    <line class="tbl-line" x1="0" y1="74" x2="210" y2="74"/>
    <text class="col-txt" x="12" y="98">Username</text><text class="col-tag" x="198" y="98">varchar</text>
    <text class="col-txt" x="12" y="123">PasswordHash</text><text class="col-tag" x="198" y="123">varchar</text>
    <text class="col-txt" x="12" y="148">FullName</text><text class="col-tag" x="198" y="148">varchar</text>
    <text class="col-txt" x="12" y="173">PhoneNumber</text><text class="col-tag" x="198" y="173">varchar</text>
    <text class="col-txt" x="12" y="198">Email</text><text class="col-tag" x="198" y="198">varchar</text>
    <text class="col-txt" x="12" y="223">IsActive</text><text class="col-tag" x="198" y="223">boolean</text>
    <text class="col-txt" x="12" y="243">CreatedAt</text><text class="col-tag" x="198" y="243">datetime</text>
  </g>

  <!-- user_roles -->
  <g transform="translate(60, 360)">
    <rect class="tbl-box" width="210" height="90" rx="4"/>
    <rect class="tbl-head" width="210" height="35" rx="4"/>
    <text class="tbl-title" x="105" y="24">user_roles</text>
    <text class="col-pk" x="12" y="60">UserId</text><text class="col-tag" x="198" y="60">int [PK,FK]</text>
    <text class="col-pk" x="12" y="82">RoleId</text><text class="col-tag" x="198" y="82">int [PK,FK]</text>
  </g>

  <!-- roles -->
  <g transform="translate(320, 320)">
    <rect class="tbl-box" width="230" height="110" rx="4"/>
    <rect class="tbl-head" width="230" height="35" rx="4"/>
    <text class="tbl-title" x="115" y="24">roles</text>
    <text class="col-pk" x="12" y="60">RoleId</text><text class="col-tag" x="218" y="60">int [PK]</text>
    <line class="tbl-line" x1="0" y1="68" x2="230" y2="68"/>
    <text class="col-txt" x="12" y="86">Name</text><text class="col-tag" x="218" y="86">varchar</text>
    <text class="col-txt" x="12" y="104">Description</text><text class="col-tag" x="218" y="104">varchar</text>
  </g>

  <!-- role_permissions -->
  <g transform="translate(320, 490)">
    <rect class="tbl-box" width="230" height="120" rx="4"/>
    <rect class="tbl-head" width="230" height="35" rx="4"/>
    <text class="tbl-title" x="115" y="24">role_permissions</text>
    <text class="col-pk" x="12" y="60">RoleId</text><text class="col-tag" x="218" y="60">int [PK,FK]</text>
    <text class="col-pk" x="12" y="84">PermissionId</text><text class="col-tag" x="218" y="84">int [PK,FK]</text>
  </g>

  <!-- permissions -->
  <g transform="translate(320, 680)">
    <rect class="tbl-box" width="230" height="115" rx="4"/>
    <rect class="tbl-head" width="230" height="35" rx="4"/>
    <text class="tbl-title" x="115" y="24">permissions</text>
    <text class="col-pk" x="12" y="60">PermissionId</text><text class="col-tag" x="218" y="60">int [PK]</text>
    <line class="tbl-line" x1="0" y1="68" x2="230" y2="68"/>
    <text class="col-txt" x="12" y="88">Code</text><text class="col-tag" x="218" y="88">varchar</text>
    <text class="col-txt" x="12" y="108">Module</text><text class="col-tag" x="218" y="108">varchar</text>
  </g>

  <!-- addresses -->
  <g transform="translate(60, 800)">
    <rect class="tbl-box" width="210" height="230" rx="4"/>
    <rect class="tbl-head" width="210" height="36" rx="4"/>
    <text class="tbl-title" x="105" y="25">addresses</text>
    <text class="col-pk" x="12" y="62">AddressId</text><text class="col-tag" x="198" y="62">int [PK]</text>
    <line class="tbl-line" x1="0" y1="70" x2="210" y2="70"/>
    <text class="col-fk" x="12" y="90">UserId</text><text class="col-tag" x="198" y="90">int [FK]</text>
    <text class="col-txt" x="12" y="114">RecipientName</text><text class="col-tag" x="198" y="114">varchar</text>
    <text class="col-txt" x="12" y="138">Phone</text><text class="col-tag" x="198" y="138">varchar</text>
    <text class="col-txt" x="12" y="162">FullAddress</text><text class="col-tag" x="198" y="162">varchar</text>
    <text class="col-txt" x="12" y="186">Latitude</text><text class="col-tag" x="198" y="186">double</text>
    <text class="col-txt" x="12" y="210">Longitude</text><text class="col-tag" x="198" y="210">double</text>
  </g>

  <!-- ===== CỘT 2: GIỎ HÀNG, SẢN PHẨM & CẤU HÌNH ===== -->
  <!-- carts -->
  <g transform="translate(610, 80)">
    <rect class="tbl-box" width="240" height="140" rx="4"/>
    <rect class="tbl-head" width="240" height="36" rx="4"/>
    <text class="tbl-title" x="120" y="25">carts</text>
    <text class="col-pk" x="12" y="62">CartId</text><text class="col-tag" x="228" y="62">int [PK]</text>
    <line class="tbl-line" x1="0" y1="70" x2="240" y2="70"/>
    <text class="col-fk" x="12" y="92">UserId</text><text class="col-tag" x="228" y="92">int [FK]</text>
    <text class="col-txt" x="12" y="116">Status</text><text class="col-tag" x="228" y="116">varchar</text>
    <text class="col-txt" x="12" y="134">CreatedAt</text><text class="col-tag" x="228" y="134">datetime</text>
  </g>

  <!-- cart_items -->
  <g transform="translate(610, 320)">
    <rect class="tbl-box" width="240" height="220" rx="4"/>
    <rect class="tbl-head" width="240" height="36" rx="4"/>
    <text class="tbl-title" x="120" y="25">cart_items</text>
    <text class="col-pk" x="12" y="62">CartItemId</text><text class="col-tag" x="228" y="62">int [PK]</text>
    <line class="tbl-line" x1="0" y1="70" x2="240" y2="70"/>
    <text class="col-fk" x="12" y="92">CartId</text><text class="col-tag" x="228" y="92">int [FK]</text>
    <text class="col-fk" x="12" y="116">ProductId</text><text class="col-tag" x="228" y="116">int [FK]</text>
    <text class="col-fk" x="12" y="140">SizeId</text><text class="col-tag" x="228" y="140">int [FK]</text>
    <text class="col-txt" x="12" y="164">Quantity</text><text class="col-tag" x="228" y="164">int</text>
    <text class="col-txt" x="12" y="188">UnitPrice</text><text class="col-tag" x="228" y="188">decimal</text>
  </g>

  <!-- cart_item_toppings -->
  <g transform="translate(610, 630)">
    <rect class="tbl-box" width="240" height="160" rx="4"/>
    <rect class="tbl-head" width="240" height="36" rx="4"/>
    <text class="tbl-title" x="120" y="25">cart_item_toppings</text>
    <text class="col-pk" x="12" y="62">Id</text><text class="col-tag" x="228" y="62">int [PK]</text>
    <line class="tbl-line" x1="0" y1="70" x2="240" y2="70"/>
    <text class="col-fk" x="12" y="92">CartItemId</text><text class="col-tag" x="228" y="92">int [FK]</text>
    <text class="col-fk" x="12" y="116">ToppingId</text><text class="col-tag" x="228" y="116">int [FK]</text>
    <text class="col-txt" x="12" y="140">Quantity / UnitPrice</text>
  </g>

  <!-- products -->
  <g transform="translate(610, 880)">
    <rect class="tbl-box" width="260" height="230" rx="4"/>
    <rect class="tbl-head" width="260" height="38" rx="4"/>
    <text class="tbl-title" x="130" y="26">products</text>
    <text class="col-pk" x="12" y="66">ProductId</text><text class="col-tag" x="248" y="66">int [PK]</text>
    <line class="tbl-line" x1="0" y1="74" x2="260" y2="74"/>
    <text class="col-fk" x="12" y="96">CategoryId</text><text class="col-tag" x="248" y="96">int [FK]</text>
    <text class="col-txt" x="12" y="122">Name</text><text class="col-tag" x="248" y="122">varchar</text>
    <text class="col-txt" x="12" y="148">BasePrice</text><text class="col-tag" x="248" y="148">decimal</text>
    <text class="col-txt" x="12" y="174">StockQuantity</text><text class="col-tag" x="248" y="174">int</text>
    <text class="col-txt" x="12" y="200">IsAvailable</text><text class="col-tag" x="248" y="200">boolean</text>
  </g>

  <!-- categories -->
  <g transform="translate(900, 960)">
    <rect class="tbl-box" width="200" height="120" rx="4"/>
    <rect class="tbl-head" width="200" height="35" rx="4"/>
    <text class="tbl-title" x="100" y="24">categories</text>
    <text class="col-pk" x="12" y="60">CategoryId</text><text class="col-tag" x="188" y="60">int [PK]</text>
    <line class="tbl-line" x1="0" y1="68" x2="200" y2="68"/>
    <text class="col-txt" x="12" y="88">Name</text><text class="col-tag" x="188" y="88">varchar</text>
    <text class="col-txt" x="12" y="108">Description</text><text class="col-tag" x="188" y="108">varchar</text>
  </g>

  <!-- product_sizes -->
  <g transform="translate(320, 930)">
    <rect class="tbl-box" width="190" height="130" rx="4"/>
    <rect class="tbl-head" width="190" height="35" rx="4"/>
    <text class="tbl-title" x="95" y="24">product_sizes</text>
    <text class="col-pk" x="12" y="60">ProductId</text><text class="col-tag" x="178" y="60">int [PK,FK]</text>
    <text class="col-pk" x="12" y="84">SizeId</text><text class="col-tag" x="178" y="84">int [PK,FK]</text>
    <line class="tbl-line" x1="0" y1="92" x2="190" y2="92"/>
    <text class="col-txt" x="12" y="112">Price / Stock</text>
  </g>

  <!-- sizes -->
  <g transform="translate(330, 1140)">
    <rect class="tbl-box" width="140" height="90" rx="4"/>
    <rect class="tbl-head" width="140" height="32" rx="4"/>
    <text class="tbl-title" x="70" y="22">sizes</text>
    <text class="col-pk" x="10" y="56">SizeId</text><text class="col-tag" x="130" y="56">int [PK]</text>
    <line class="tbl-line" x1="0" y1="64" x2="140" y2="64"/>
    <text class="col-txt" x="10" y="82">Name</text><text class="col-tag" x="130" y="82">varchar</text>
  </g>

  <!-- product_toppings -->
  <g transform="translate(420, 1160)">
    <rect class="tbl-box" width="180" height="100" rx="4"/>
    <rect class="tbl-head" width="180" height="32" rx="4"/>
    <text class="tbl-title" x="90" y="22">product_toppings</text>
    <text class="col-pk" x="10" y="56">ProductId</text><text class="col-tag" x="170" y="56">int [PK,FK]</text>
    <text class="col-pk" x="10" y="80">ToppingId</text><text class="col-tag" x="170" y="80">int [PK,FK]</text>
  </g>

  <!-- toppings -->
  <g transform="translate(60, 1120)">
    <rect class="tbl-box" width="220" height="170" rx="4"/>
    <rect class="tbl-head" width="220" height="35" rx="4"/>
    <text class="tbl-title" x="110" y="24">toppings</text>
    <text class="col-pk" x="12" y="60">ToppingId</text><text class="col-tag" x="208" y="60">int [PK]</text>
    <line class="tbl-line" x1="0" y1="68" x2="220" y2="68"/>
    <text class="col-txt" x="12" y="88">Name</text><text class="col-tag" x="208" y="88">varchar</text>
    <text class="col-txt" x="12" y="110">Price</text><text class="col-tag" x="208" y="110">decimal</text>
    <text class="col-txt" x="12" y="132">StockQuantity</text><text class="col-tag" x="208" y="132">int</text>
    <text class="col-txt" x="12" y="154">IsAvailable</text><text class="col-tag" x="208" y="154">boolean</text>
  </g>

  <!-- ===== CỘT 3: ĐƠN HÀNG & TIẾN TRÌNH ===== -->
  <!-- orders -->
  <g transform="translate(1150, 100)">
    <rect class="tbl-box" width="280" height="380" rx="4"/>
    <rect class="tbl-head" width="280" height="40" rx="4"/>
    <text class="tbl-title" x="140" y="27">orders</text>
    <text class="col-pk" x="14" y="68">OrderId</text><text class="col-tag" x="266" y="68">int [PK]</text>
    <line class="tbl-line" x1="0" y1="76" x2="280" y2="76"/>
    <text class="col-fk" x="14" y="98">UserId</text><text class="col-tag" x="266" y="98">int [FK]</text>
    <text class="col-fk" x="14" y="124">AddressId</text><text class="col-tag" x="266" y="124">int [FK]</text>
    <text class="col-fk" x="14" y="150">VoucherId</text><text class="col-tag" x="266" y="150">int [FK]</text>
    <text class="col-txt" x="14" y="176">OrderDate</text><text class="col-tag" x="266" y="176">datetime</text>
    <text class="col-txt" x="14" y="202">SubTotal</text><text class="col-tag" x="266" y="202">decimal</text>
    <text class="col-txt" x="14" y="228">ShippingFee</text><text class="col-tag" x="266" y="228">decimal</text>
    <text class="col-txt" x="14" y="254">OrderDiscount</text><text class="col-tag" x="266" y="254">decimal</text>
    <text class="col-txt" x="14" y="280">TotalAmount</text><text class="col-tag" x="266" y="280">decimal</text>
    <text class="col-txt" x="14" y="306">PaymentMethod</text><text class="col-tag" x="266" y="306">varchar</text>
    <text class="col-txt" x="14" y="332">PaymentStatus</text><text class="col-tag" x="266" y="332">varchar</text>
    <text class="col-txt" x="14" y="358">CurrentStatus</text><text class="col-tag" x="266" y="358">varchar</text>
  </g>

  <!-- order_details -->
  <g transform="translate(1150, 560)">
    <rect class="tbl-box" width="280" height="230" rx="4"/>
    <rect class="tbl-head" width="280" height="36" rx="4"/>
    <text class="tbl-title" x="140" y="25">order_details</text>
    <text class="col-pk" x="14" y="62">OrderDetailId</text><text class="col-tag" x="266" y="62">int [PK]</text>
    <line class="tbl-line" x1="0" y1="70" x2="280" y2="70"/>
    <text class="col-fk" x="14" y="92">OrderId</text><text class="col-tag" x="266" y="92">int [FK]</text>
    <text class="col-fk" x="14" y="118">ProductId</text><text class="col-tag" x="266" y="118">int [FK]</text>
    <text class="col-fk" x="14" y="144">SizeId</text><text class="col-tag" x="266" y="144">int [FK]</text>
    <text class="col-txt" x="14" y="170">Quantity</text><text class="col-tag" x="266" y="170">int</text>
    <text class="col-txt" x="14" y="196">UnitPrice</text><text class="col-tag" x="266" y="196">decimal</text>
    <text class="col-txt" x="14" y="220">Note</text><text class="col-tag" x="266" y="220">varchar</text>
  </g>

  <!-- order_detail_toppings -->
  <g transform="translate(1150, 870)">
    <rect class="tbl-box" width="280" height="150" rx="4"/>
    <rect class="tbl-head" width="280" height="36" rx="4"/>
    <text class="tbl-title" x="140" y="25">order_detail_toppings</text>
    <text class="col-pk" x="14" y="62">Id</text><text class="col-tag" x="266" y="62">int [PK]</text>
    <line class="tbl-line" x1="0" y1="70" x2="280" y2="70"/>
    <text class="col-fk" x="14" y="92">OrderDetailId</text><text class="col-tag" x="266" y="92">int [FK]</text>
    <text class="col-fk" x="14" y="116">ToppingId</text><text class="col-tag" x="266" y="116">int [FK]</text>
    <text class="col-txt" x="14" y="140">Quantity / UnitPrice</text>
  </g>

  <!-- order_status_histories -->
  <g transform="translate(1150, 1070)">
    <rect class="tbl-box" width="280" height="170" rx="4"/>
    <rect class="tbl-head" width="280" height="36" rx="4"/>
    <text class="tbl-title" x="140" y="25">order_status_histories</text>
    <text class="col-pk" x="14" y="62">HistoryId</text><text class="col-tag" x="266" y="62">int [PK]</text>
    <line class="tbl-line" x1="0" y1="70" x2="280" y2="70"/>
    <text class="col-fk" x="14" y="92">OrderId</text><text class="col-tag" x="266" y="92">int [FK]</text>
    <text class="col-fk" x="14" y="118">ChangedBy</text><text class="col-tag" x="266" y="118">int [FK]</text>
    <text class="col-txt" x="14" y="142">Status</text><text class="col-tag" x="266" y="142">varchar</text>
    <text class="col-txt" x="14" y="162">ChangedAt</text><text class="col-tag" x="266" y="162">datetime</text>
  </g>

  <!-- ===== CỘT 4: VOUCHERS, PAYMENTS, FEEDBACKS ===== -->
  <!-- vouchers -->
  <g transform="translate(1700, 100)">
    <rect class="tbl-box" width="260" height="230" rx="4"/>
    <rect class="tbl-head" width="260" height="38" rx="4"/>
    <text class="tbl-title" x="130" y="26">vouchers</text>
    <text class="col-pk" x="12" y="66">VoucherId</text><text class="col-tag" x="248" y="66">int [PK]</text>
    <line class="tbl-line" x1="0" y1="74" x2="260" y2="74"/>
    <text class="col-txt" x="12" y="96">Code</text><text class="col-tag" x="248" y="96">varchar</text>
    <text class="col-txt" x="12" y="122">DiscountValue</text><text class="col-tag" x="248" y="122">decimal</text>
    <text class="col-txt" x="12" y="148">MinOrderValue</text><text class="col-tag" x="248" y="148">decimal</text>
    <text class="col-txt" x="12" y="174">StartDate</text><text class="col-tag" x="248" y="174">datetime</text>
    <text class="col-txt" x="12" y="200">EndDate</text><text class="col-tag" x="248" y="200">datetime</text>
    <text class="col-txt" x="12" y="222">IsActive</text><text class="col-tag" x="248" y="222">boolean</text>
  </g>

  <!-- user_vouchers -->
  <g transform="translate(1700, 400)">
    <rect class="tbl-box" width="260" height="170" rx="4"/>
    <rect class="tbl-head" width="260" height="36" rx="4"/>
    <text class="tbl-title" x="130" y="25">user_vouchers</text>
    <text class="col-pk" x="12" y="62">Id</text><text class="col-tag" x="248" y="62">int [PK]</text>
    <line class="tbl-line" x1="0" y1="70" x2="260" y2="70"/>
    <text class="col-fk" x="12" y="92">UserId</text><text class="col-tag" x="248" y="92">int [FK]</text>
    <text class="col-fk" x="12" y="118">VoucherId</text><text class="col-tag" x="248" y="118">int [FK]</text>
    <text class="col-txt" x="12" y="142">UsageLimitPerUser</text><text class="col-tag" x="248" y="142">int</text>
    <text class="col-txt" x="12" y="162">UsedCount</text><text class="col-tag" x="248" y="162">int</text>
  </g>

  <!-- payments -->
  <g transform="translate(1700, 650)">
    <rect class="tbl-box" width="260" height="190" rx="4"/>
    <rect class="tbl-head" width="260" height="36" rx="4"/>
    <text class="tbl-title" x="130" y="25">payments</text>
    <text class="col-pk" x="12" y="62">PaymentId</text><text class="col-tag" x="248" y="62">int [PK]</text>
    <line class="tbl-line" x1="0" y1="70" x2="260" y2="70"/>
    <text class="col-fk" x="12" y="92">OrderId</text><text class="col-tag" x="248" y="92">int [FK]</text>
    <text class="col-txt" x="12" y="118">PaymentMethod</text><text class="col-tag" x="248" y="118">varchar</text>
    <text class="col-txt" x="12" y="142">Amount</text><text class="col-tag" x="248" y="142">decimal</text>
    <text class="col-txt" x="12" y="166">PaymentStatus</text><text class="col-tag" x="248" y="166">varchar</text>
    <text class="col-txt" x="12" y="184">PaidAt</text><text class="col-tag" x="248" y="184">datetime</text>
  </g>

  <!-- feedbacks -->
  <g transform="translate(1700, 950)">
    <rect class="tbl-box" width="260" height="230" rx="4"/>
    <rect class="tbl-head" width="260" height="36" rx="4"/>
    <text class="tbl-title" x="130" y="25">feedbacks</text>
    <text class="col-pk" x="12" y="62">FeedbackId</text><text class="col-tag" x="248" y="62">int [PK]</text>
    <line class="tbl-line" x1="0" y1="70" x2="260" y2="70"/>
    <text class="col-fk" x="12" y="92">ProductId</text><text class="col-tag" x="248" y="92">int [FK]</text>
    <text class="col-fk" x="12" y="118">UserId</text><text class="col-tag" x="248" y="118">int [FK]</text>
    <text class="col-fk" x="12" y="144">OrderDetailId</text><text class="col-tag" x="248" y="144">int [FK]</text>
    <text class="col-txt" x="12" y="170">Rating</text><text class="col-tag" x="248" y="170">int (1-5)</text>
    <text class="col-txt" x="12" y="196">Comment</text><text class="col-tag" x="248" y="196">varchar</text>
    <text class="col-txt" x="12" y="220">CreatedAt</text><text class="col-tag" x="248" y="220">datetime</text>
  </g>

</svg>
"""

with open(r"d:\hoc tap\PTPMMNM\BE_2\CafeShop\erd_compact.svg", "w", encoding="utf-8") as f:
    f.write(svg_content)

print("SVG written successfully")
