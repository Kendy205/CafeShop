import { useEffect, useMemo, useState } from 'react'
import { useCheckoutVoucher } from '../../hooks/checkout/useCheckoutVoucher'
import { useCheckoutMap } from '../../hooks/checkout/useCheckoutMap'
import { useDispatch, useSelector } from 'react-redux'
import { useLocation, useNavigate } from 'react-router-dom'
import { message } from 'antd'
import { AppToast } from '../../components/common/AppNotification'

// Redux Actions & Slices
import { getAddresses } from '../../redux/actions/user/addressAction'
import { getAvailableVouchers } from '../../redux/actions/user/voucherAction'
import { submitOrder } from '../../redux/actions/user/orderAction'
import { getCart } from '../../redux/actions/user/cartAction'
import {
    clearOrderStatus,
    CAFE_LAT as DEFAULT_CAFE_LAT,
    CAFE_LNG as DEFAULT_CAFE_LNG,
} from '../../redux/slices/user/orderSlice'

// Services & Helpers

import { calcLineTotal } from '../../utils/helpers/format'

// Components
import LoadingLink from '../../components/loading/LoadingLink'
import MapboxAddressPicker from '../../components/map/MapboxAddressPicker'
import {
    VoucherModal,
    SavedAddressList,
    PaymentMethodSection,
    OrderSummarySidebar,
} from '../../components/order'

// Tab constants
const TAB_SAVED = 'saved'
const TAB_MAP = 'map'

// Regex số điện thoại chuẩn Việt Nam (0 hoặc +84 theo sau bởi 9-10 số)
const VIETNAM_PHONE_REGEX = /^(0|\+84)\d{9,10}$/

/**
 * CheckoutPage Component
 * Trang thanh toán & đặt hàng tích hợp Mapbox tính khoảng cách và phí vận chuyển tự động.
 * Quản lý logic chọn voucher, địa chỉ giao hàng và phương thức thanh toán.
 */
export default function CheckoutPage() {
    const dispatch = useDispatch()
    const navigate = useNavigate()
    const location = useLocation()

    // ── Cart & Buy Now state ───────────────────────────────────────────────
    const isBuyNow = Boolean(location.state?.buyNow)
    const buyNowItems = location.state?.buyNowItems
    const cartItems = useSelector((s) => s.user.cart.items)
    const cartTotal = useSelector((s) => s.user.cart.totalPrice)
    const items = isBuyNow && buyNowItems?.length ? buyNowItems : cartItems

    // ── Redux Store selectors ──────────────────────────────────────────────
    const { user } = useSelector((s) => s.app.auth)
    const addresses = useSelector((s) => s.user.address.items)
    const vouchers = useSelector((s) => s.user.voucher.items)
    const { submitting } = useSelector((s) => s.user.order)

    // Đọc config cửa hàng từ store (gồm có latitude, longitude)
    const { profile: storeProfile } = useSelector((s) => s.app.storeProfile || {})
    const cafeLat = storeProfile?.latitude
    const cafeLng = storeProfile?.longitude

    // ── Address states ─────────────────────────────────────────────────────
    const [addressId, setAddressId] = useState('')
    const [addressTab, setAddressTab] = useState(TAB_SAVED)
    const [mapAddress, setMapAddress] = useState(null) // { address, lat, lng, distanceKm }

    // Thông tin người nhận khi chọn địa chỉ mới trên bản đồ (tự động prefill từ user)
    const [recipientName, setRecipientName] = useState(user?.fullName || '')
    const [phone, setPhone] = useState(user?.phoneNumber || user?.phone || '')

    // ── Payment & Voucher states ───────────────────────────────────────────
    const [paymentMethod, setPaymentMethod] = useState('COD')

    const [note, setNote] = useState(location.state?.note || '')

    // ── Bootstrap Data ─────────────────────────────────────────────────────
    useEffect(() => {
        dispatch(clearOrderStatus())
        dispatch(getAddresses())
        dispatch(getAvailableVouchers())
        if (!isBuyNow) dispatch(getCart())
    }, [dispatch, isBuyNow])

    // Tự động đồng bộ thông tin họ tên & SĐT từ tài khoản hoặc địa chỉ
    useEffect(() => {
        if (user) {
            setRecipientName((prev) => prev || user.fullName || '')
            setPhone((prev) => prev || user.phoneNumber || user.phone || '')
        }
    }, [user])

    // Bước 1: Tự động tick chọn địa chỉ mặc định (hoặc địa chỉ đầu tiên)
    useEffect(() => {
        if (addresses.length > 0 && !addressId) {
            const defaultAddr = addresses.find((a) => a.isDefault) || addresses[0]
            if (defaultAddr) {
                setAddressId(String(defaultAddr.addressId))
                setRecipientName((prev) => prev || defaultAddr.recipientName || user?.fullName || '')
                setPhone((prev) => prev || defaultAddr.phone || user?.phoneNumber || user?.phone || '')
            }
        }
    }, [addresses, addressId, user])

    const selectedAddressId =
        addressId || String((addresses.find((a) => a.isDefault) || addresses[0])?.addressId ?? '')

    // Tạm tính tiền hàng
    const subtotal = useMemo(() => {
        if (!isBuyNow && cartTotal) return cartTotal
        return items.reduce((s, i) => s + calcLineTotal(i), 0)
    }, [isBuyNow, cartTotal, items])

    // Đối tượng địa chỉ đã lưu đang được chọn
    const selectedAddr = useMemo(() => {
        return addresses.find((a) => String(a.addressId) === String(selectedAddressId))
    }, [addresses, selectedAddressId])

    // Xử lý chuyển tab địa chỉ (xóa lỗi cũ và đồng bộ dữ liệu)
    const handleSwitchAddressTab = (tab) => {
        setAddressTab(tab)
        setShippingError('')
        if (tab === TAB_MAP) {
            setRecipientName((prev) => prev || selectedAddr?.recipientName || user?.fullName || '')
            setPhone((prev) => prev || selectedAddr?.phone || user?.phoneNumber || user?.phone || '')
        }
    }

    const {
        savedDistanceKm,
        distanceCalculating,
        currentDistanceKm,
        shippingFee,
        feeCalculating,
        shippingError,
        setShippingError,
        isShippingError
    } = useCheckoutMap({
        addressTab,
        selectedAddr,
        cafeLat,
        cafeLng,
        mapAddress,
        subtotal,
        TAB_SAVED,
        TAB_MAP
    })

    // ── Gọn gàng lại bằng Custom Hook ──────────────────────────────────────
    const {
        voucherCode,
        voucherInput,
        voucherResult,
        voucherChecking,
        showVoucherModal,
        discountAmount,
        setShowVoucherModal,
        handleVoucherInputChange,
        handleApplyManual,
        handleClearVoucher,
        applyVoucher
    } = useCheckoutVoucher(isBuyNow, buyNowItems, currentDistanceKm)

    // ── Kiểm tra điều kiện Submit & Validation SĐT ──────────────────────────
    const trimmedPhone = phone.trim()
    const isPhoneValid = VIETNAM_PHONE_REGEX.test(trimmedPhone)
    const phoneHasError = Boolean(trimmedPhone) && !isPhoneValid

    const mapValid = Boolean(mapAddress) && Boolean(recipientName.trim()) && isPhoneValid
    const hasValidAddress =
        addressTab === TAB_SAVED
            ? Boolean(selectedAddressId) && !distanceCalculating
            : mapValid

    const canSubmit = hasValidAddress && !shippingError && !isShippingError && !feeCalculating && !distanceCalculating

    // ── Submit Đơn Hàng ────────────────────────────────────────────────────
    const submit = async (e) => {
        e.preventDefault()
        if (addressTab === TAB_MAP && !isPhoneValid) {
            AppToast.warning('Số điện thoại người nhận không hợp lệ (VD: 0987654321)!')
            return
        }
        if (!canSubmit) return

        let payload = {
            isBuyNow: Boolean(isBuyNow),
            paymentMethod: paymentMethod.toUpperCase() === 'VNPAY' ? 'VNPAY' : 'COD',
            voucherCode: voucherCode.trim() || null,
            note: note.trim() || null,
        }

        if (addressTab === TAB_SAVED) {
            // Cách 1: Đặt bằng Địa chỉ đã lưu
            payload = {
                ...payload,
                addressId: Number(selectedAddressId),
                newAddressString: null,
                recipientName: null,
                phone: null,
                latitude: null,
                longitude: null,
                distanceKm: Number(savedDistanceKm ?? 0),
            }
        } else {
            // Cách 2: Đặt bằng Địa chỉ mới từ Mapbox
            payload = {
                ...payload,
                addressId: null,
                newAddressString: mapAddress.address,
                recipientName: recipientName.trim(),
                phone: phone.trim(),
                latitude: mapAddress.lat != null ? Number(mapAddress.lat) : null,
                longitude: mapAddress.lng != null ? Number(mapAddress.lng) : null,
                distanceKm: Number(mapAddress.distanceKm ?? 0),
            }
        }

        if (isBuyNow) {
            payload.items = items.map((i) => ({
                productId: Number(i.productId),
                sizeId: i.sizeId != null ? Number(i.sizeId) : null,
                quantity: Number(i.quantity),
                toppings: (i.toppings || []).map((t) => ({
                    toppingId: Number(t.toppingId),
                    quantity: Number(t.quantity || 1),
                })),
            }))
        } else {
            payload.items = null
        }

        const result = await dispatch(submitOrder(payload))
        if (submitOrder.fulfilled.match(result)) {
            if (!isBuyNow) {
                dispatch(getCart()) // Giỏ hàng tự động làm mới sau khi đặt thành công
            }
            const data = result.payload
            const paymentUrl = data?.paymentUrl || data?.vnpUrl || data?.url
            if (paymentUrl && paymentMethod.toUpperCase() === 'VNPAY') {
                window.location.href = paymentUrl
                return
            }
            navigate('/order-success')
        } else {
            /* API Error Modal will handle this */
        }
    }

    // ── Guard giỏ hàng trống ───────────────────────────────────────────────
    if (!items.length) {
        return (
            <div className="rounded-2xl bg-white p-8 text-center shadow-xs">
                <p className="text-slate-600">Chưa có món nào để thanh toán.</p>
                <LoadingLink
                    to="/"
                    className="mt-3 inline-block font-semibold text-sky-800 hover:text-sky-900 underline"
                >
                    Về thực đơn
                </LoadingLink>
            </div>
        )
    }

    return (
        <>
            {/* Modal Chọn Voucher */}
            {showVoucherModal && (
                <VoucherModal
                    vouchers={vouchers}
                    onSelect={applyVoucher}
                    onClose={() => setShowVoucherModal(false)}
                />
            )}

            <form onSubmit={submit} className="grid gap-6 lg:grid-cols-3">
                <div className="space-y-4 lg:col-span-2">
                    <h1 className="text-2xl font-bold text-slate-800">Thanh toán</h1>

                    {/* ── Khối Địa chỉ giao hàng ── */}
                    <section className="rounded-2xl bg-white p-5 shadow-xs">
                        <div className="mb-4 flex items-center justify-between">
                            <h2 className="font-semibold text-slate-800">📍 Địa chỉ giao hàng</h2>
                            <LoadingLink
                                to="/addresses"
                                className="text-sm font-medium text-sky-800 hover:underline"
                            >
                                Quản lý địa chỉ
                            </LoadingLink>
                        </div>

                        {/* Bộ chuyển Tab: Địa chỉ đã lưu vs Chọn trên bản đồ */}
                        <div className="mb-4 flex gap-2">
                            <button
                                type="button"
                                onClick={() => handleSwitchAddressTab(TAB_SAVED)}
                                className={`rounded-3xl px-4 py-2 text-sm font-medium transition-all cursor-pointer ${addressTab === TAB_SAVED
                                    ? 'bg-sky-800 text-white shadow-xs'
                                    : 'border border-slate-200 text-slate-600 hover:bg-slate-50'
                                    }`}
                            >
                                📋 Địa chỉ đã lưu
                            </button>
                            <button
                                type="button"
                                onClick={() => handleSwitchAddressTab(TAB_MAP)}
                                className={`rounded-3xl px-4 py-2 text-sm font-medium transition-all cursor-pointer ${addressTab === TAB_MAP
                                    ? 'bg-sky-800 text-white shadow-xs'
                                    : 'border border-slate-200 text-slate-600 hover:bg-slate-50'
                                    }`}
                            >
                                🗺️ Chọn trên bản đồ
                            </button>
                        </div>

                        {/* Nội dung Tab: Địa chỉ đã lưu */}
                        {addressTab === TAB_SAVED && (
                            <SavedAddressList
                                addresses={addresses}
                                selectedAddressId={selectedAddressId}
                                onSelectAddress={setAddressId}
                                savedDistanceKm={savedDistanceKm}
                                distanceCalculating={distanceCalculating}
                                shippingError={shippingError}
                            />
                        )}

                        {/* Nội dung Tab: Bản đồ Mapbox */}
                        {addressTab === TAB_MAP && (
                            <div className="space-y-3">
                                <div className="grid grid-cols-2 gap-3">
                                    <div>
                                        <label className="mb-1 block text-xs font-semibold text-slate-700">
                                            Tên người nhận <span className="text-red-500">*</span>
                                        </label>
                                        <input
                                            type="text"
                                            value={recipientName}
                                            onChange={(e) => setRecipientName(e.target.value)}
                                            placeholder="Nguyễn Văn A"
                                            className="w-full rounded-3xl border border-slate-200 px-3 py-2 text-sm outline-none focus:border-sky-500 focus:ring-1 focus:ring-sky-200"
                                            required={addressTab === TAB_MAP}
                                        />
                                    </div>
                                    <div>
                                        <label className="mb-1 block text-xs font-semibold text-slate-700">
                                            Số điện thoại <span className="text-red-500">*</span>
                                        </label>
                                        <input
                                            type="tel"
                                            value={phone}
                                            onChange={(e) => setPhone(e.target.value)}
                                            placeholder="0987654321"
                                            className={`w-full rounded-3xl border px-3 py-2 text-sm outline-none transition ${
                                                phoneHasError
                                                    ? 'border-red-400 bg-red-50/20 text-red-900 focus:border-red-500 focus:ring-1 focus:ring-red-200'
                                                    : 'border-slate-200 focus:border-sky-500 focus:ring-1 focus:ring-sky-200'
                                            }`}
                                            required={addressTab === TAB_MAP}
                                        />
                                        {phoneHasError && (
                                            <p className="mt-1 text-[11px] font-medium text-red-600">
                                                Số điện thoại không hợp lệ (VD: 0987654321 hoặc +84...)
                                            </p>
                                        )}
                                    </div>
                                </div>

                                <MapboxAddressPicker
                                    storeLat={cafeLat}
                                    storeLng={cafeLng}
                                    onAddressSelected={setMapAddress}
                                />

                                {!mapValid && (
                                    <div className="rounded-3xl bg-sky-50 border border-sky-200/80 p-2.5 text-xs text-sky-800 flex items-center gap-1.5">
                                        <span>💡</span>
                                        <span>
                                            {!recipientName.trim()
                                                ? 'Vui lòng nhập tên người nhận để giao hàng'
                                                : !trimmedPhone
                                                    ? 'Vui lòng nhập số điện thoại người nhận'
                                                    : !isPhoneValid
                                                        ? 'Số điện thoại không đúng định dạng (VD: 0987654321)'
                                                        : 'Vui lòng tìm kiếm hoặc click chọn vị trí giao hàng trên bản đồ'}
                                        </span>
                                    </div>
                                )}
                            </div>
                        )}
                    </section>

                    {/* ── Khối Phương thức thanh toán & Voucher ── */}
                    <PaymentMethodSection
                        paymentMethod={paymentMethod}
                        setPaymentMethod={setPaymentMethod}
                        voucherInput={voucherInput}
                        onVoucherInputChange={handleVoucherInputChange}
                        onApplyManual={handleApplyManual}
                        onClearVoucher={handleClearVoucher}
                        onOpenVoucherModal={() => setShowVoucherModal(true)}
                        voucherChecking={voucherChecking}
                        voucherResult={voucherResult}
                        note={note}
                        setNote={setNote}
                    />
                </div>

                {/* ── Sidebar Tóm tắt đơn hàng ── */}
                <OrderSummarySidebar
                    items={items}
                    subtotal={subtotal}
                    currentDistanceKm={currentDistanceKm}
                    shippingFee={shippingFee}
                    feeCalculating={feeCalculating}
                    discountAmount={discountAmount}
                    submitting={submitting}
                    canSubmit={canSubmit}
                    shippingError={shippingError}
                    isShippingError={isShippingError}
                    addressTab={addressTab}
                    mapValid={mapValid}
                />
            </form>
        </>
    )
}
