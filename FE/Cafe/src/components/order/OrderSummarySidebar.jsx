import { useState } from 'react'
import { calcLineTotal, formatVnd, itemDisplayName, toppingLabel } from '../../utils/helpers/format'
import {
    ShoppingCartOutlined,
    SafetyCertificateOutlined,
    ThunderboltOutlined,
    TagOutlined,
    CheckCircleOutlined,
    LoadingOutlined,
} from '@ant-design/icons'

/**
 * OrderSummarySidebar Component
 * Giao diện tóm tắt đơn hàng hiện đại, sang trọng và đồng nhất.
 * Quản lý tính toán: Tạm tính, Phí vận chuyển (kèm khoảng cách km), Giảm giá voucher và Tổng cộng.
 */
export default function OrderSummarySidebar({
    items = [],
    subtotal = 0,
    currentDistanceKm = 0,
    shippingFee = 0,
    feeCalculating = false,
    discountAmount = 0,
    submitting = false,
    canSubmit = false,
    shippingError = '',
    isShippingError = false,
    addressTab = 'saved',
    mapValid = false,
}) {
    const [showAllItems, setShowAllItems] = useState(false)
    const [expandedToppings, setExpandedToppings] = useState({})

    const toggleTopping = (key) => {
        setExpandedToppings((prev) => ({
            ...prev,
            [key]: !prev[key],
        }))
    }

    const finalTotal = Math.max(0, subtotal + shippingFee - discountAmount)
    const totalQuantity = items.reduce((sum, item) => sum + (Number(item.quantity) || 1), 0)
    const isFreeship = currentDistanceKm > 0 && shippingFee === 0 && !feeCalculating && !isShippingError

    const visibleItems = showAllItems ? items : items.slice(0, 2)

    return (
        <aside className="sticky top-24 h-fit rounded-3xl border border-slate-200/90 bg-white p-5 shadow-lg shadow-slate-200/40 backdrop-blur-sm transition-all">
            {/* ── Tiêu đề & Đếm số lượng món ── */}
            <div className="mb-4 flex items-center justify-between border-b border-slate-100 pb-3.5">
                <div className="flex items-center gap-2">
                    <span className="flex h-8 w-8 items-center justify-center rounded-3xl bg-sky-100/80 text-base text-sky-900 shadow-2xs">
                        <ShoppingCartOutlined />
                    </span>
                    <h2 className="font-bold text-slate-800 text-base">Đơn hàng của bạn</h2>
                </div>
                <span className="rounded-full bg-slate-100 px-2.5 py-0.5 text-xs font-semibold text-slate-600">
                    {totalQuantity} món
                </span>
            </div>

            {/* ── Danh sách món ăn/đồ uống (ẩn thanh cuộn xấu, hỗ trợ thu gọn) ── */}
            <ul className="max-h-96 divide-y divide-slate-100/80 overflow-y-auto pr-1 text-sm no-scrollbar">
                {visibleItems.map((i, idx) => {
                    const itemKey = i.cartItemId || idx
                    const isToppingExpanded = Boolean(expandedToppings[itemKey])

                    const toppingSum = (i.toppings || []).reduce(
                        (sum, t) => sum + Number(t.price ?? t.unitPrice ?? 0),
                        0
                    )
                    const sizePrice =
                        i.sizePrice != null && i.sizePrice !== ''
                            ? Number(i.sizePrice)
                            : i.basePrice != null && i.basePrice !== ''
                            ? Number(i.basePrice)
                            : i.unitPrice != null && i.unitPrice !== ''
                            ? Math.max(0, Number(i.unitPrice) - toppingSum)
                            : 0

                    const itemTotal = Number(i.totalItemPrice ?? calcLineTotal(i))

                    return (
                        <li key={itemKey} className="py-3 first:pt-0 last:pb-1">
                            {/* Header món: Ảnh + Tên món + Số lượng */}
                            <div className="flex items-start gap-2.5">
                                {i.imageUrl ? (
                                    <img
                                        src={i.imageUrl}
                                        alt={itemDisplayName(i)}
                                        className="h-10 w-10 shrink-0 rounded-lg object-cover bg-slate-100 border border-slate-200"
                                    />
                                ) : (
                                    <div className="flex h-10 w-10 shrink-0 items-center justify-center rounded-lg bg-slate-100 text-slate-400 border border-slate-200 text-lg">
                                        ☕
                                    </div>
                                )}
                                <div className="flex-1 min-w-0">
                                    <p className="font-semibold text-slate-800 text-sm leading-snug truncate">
                                        {itemDisplayName(i)}
                                        <span className="ml-1.5 inline-block rounded-md bg-sky-50 px-1.5 py-0.2 text-xs font-bold text-sky-800">
                                            ×{i.quantity}
                                        </span>
                                    </p>

                                    {/* 1. Giá của size */}
                                    <div className="mt-1 flex items-center justify-between text-[11px] text-slate-500">
                                        <span>
                                            Size: <span className="font-semibold text-slate-700">{i.sizeName || 'Tiêu chuẩn'}</span>
                                        </span>
                                        <span className="font-semibold text-slate-700">
                                            {formatVnd(sizePrice)}
                                        </span>
                                    </div>
                                </div>
                            </div>

                            {/* 2. Giá của topping (hỗ trợ thu gọn/mở rộng gọn gàng) */}
                            {i.toppings?.length > 0 && (
                                <div className="mt-2">
                                    <button
                                        type="button"
                                        onClick={() => toggleTopping(itemKey)}
                                        className="flex items-center justify-between w-full rounded-xl bg-slate-50/90 px-2.5 py-1 text-[11px] text-slate-600 hover:bg-slate-100 transition-colors border border-slate-100 cursor-pointer"
                                    >
                                        <span className="font-medium text-slate-700 flex items-center gap-1">
                                            <span>Topping ({i.toppings.length})</span>
                                            <span className="text-sky-800 font-semibold">(+{formatVnd(toppingSum)})</span>
                                        </span>
                                        <span className="text-[10px] text-slate-400 font-bold flex items-center gap-1">
                                            <span>{isToppingExpanded ? 'Thu gọn' : 'Chi tiết'}</span>
                                            <span className="text-[8px]">{isToppingExpanded ? '▲' : '▼'}</span>
                                        </span>
                                    </button>

                                    {isToppingExpanded && (
                                        <ul className="mt-1.5 space-y-1 rounded-2xl bg-slate-50/80 p-2 text-[11px] text-slate-500 border border-slate-100">
                                            {i.toppings.map((t, tIdx) => {
                                                const topPrice = Number(t.price ?? t.unitPrice ?? 0)
                                                return (
                                                    <li key={tIdx} className="flex items-center justify-between gap-1.5">
                                                        <div className="flex items-center gap-1.5 min-w-0">
                                                            <span className="text-sky-700 font-medium">+</span>
                                                            {t.imageUrl && (
                                                                <img
                                                                    src={t.imageUrl}
                                                                    alt={toppingLabel(t)}
                                                                    className="h-4 w-4 shrink-0 rounded-full object-cover bg-slate-100 border border-slate-200"
                                                                />
                                                            )}
                                                            <span className="truncate">{toppingLabel(t)}</span>
                                                        </div>
                                                        <span className="shrink-0 font-medium text-sky-800">
                                                            +{formatVnd(topPrice)}
                                                        </span>
                                                    </li>
                                                )
                                            })}
                                        </ul>
                                    )}
                                </div>
                            )}

                            {/* 3. Tổng tiền của mỗi item */}
                            <div className="mt-2 flex items-baseline justify-between border-t border-dashed border-slate-100 pt-1.5 text-xs">
                                <span className="text-slate-500 font-medium">
                                    Tổng tiền món{i.quantity > 1 ? ` (${i.quantity} ly)` : ''}:
                                </span>
                                <span className="font-bold text-slate-800 text-sm">
                                    {formatVnd(itemTotal)}
                                </span>
                            </div>
                        </li>
                    )
                })}
            </ul>

            {/* Nút Xem thêm / Thu gọn danh sách món khi có > 2 sản phẩm */}
            {items.length > 2 && (
                <button
                    type="button"
                    onClick={() => setShowAllItems(!showAllItems)}
                    className="mt-2.5 w-full flex items-center justify-center gap-1.5 py-1.5 text-xs font-bold text-sky-800 hover:text-sky-950 bg-sky-50/80 hover:bg-sky-100 rounded-xl transition-all border border-sky-100 cursor-pointer"
                >
                    <span>{showAllItems ? 'Thu gọn danh sách món' : `Xem thêm ${items.length - 2} món khác`}</span>
                    <span className="text-[9px]">
                        {showAllItems ? '▲' : '▼'}
                    </span>
                </button>
            )}

            {/* ── Khối chi tiết thanh toán ── */}
            <div className="mt-4 space-y-2.5 border-t border-slate-100 pt-3.5 text-sm">
                {/* Tạm tính */}
                <div className="flex items-center justify-between text-slate-600">
                    <span>Tạm tính tiền hàng</span>
                    <span className="font-semibold text-slate-800">{formatVnd(subtotal)}</span>
                </div>

                {/* Phí vận chuyển */}
                <div className="flex items-center justify-between text-slate-600">
                    <div className="flex items-center gap-1.5">
                        <span>Phí vận chuyển</span>
                        {currentDistanceKm > 0 && (
                            <span className="inline-flex items-center gap-0.5 rounded-md bg-sky-50 border border-sky-200/60 px-1.5 py-0.5 text-[10px] font-bold text-sky-800" title="Khoảng cách tính phí">
                                <span>📍</span>
                                <span>{currentDistanceKm} km</span>
                            </span>
                        )}
                    </div>

                    <div>
                        {feeCalculating ? (
                            <span className="inline-flex items-center gap-1 text-xs font-medium text-sky-700">
                                <LoadingOutlined className="animate-spin text-xs" />
                                <span>Đang tính...</span>
                            </span>
                        ) : currentDistanceKm <= 0 ? (
                            <span className="text-xs text-slate-400 italic">Chọn địa chỉ</span>
                        ) : isShippingError ? (
                            <span className="font-bold text-red-500">---</span>
                        ) : isFreeship ? (
                            <span className="inline-flex items-center gap-1 rounded-md bg-emerald-50 px-2 py-0.5 text-xs font-bold text-emerald-700 border border-emerald-200">
                                <span>🎉</span>
                                <span>Miễn phí</span>
                            </span>
                        ) : (
                            <span className="font-bold text-slate-800">{formatVnd(shippingFee)}</span>
                        )}
                    </div>
                </div>

                {/* Giảm giá voucher nếu có */}
                {discountAmount > 0 && (
                    <div className="flex items-center justify-between text-emerald-700 font-medium">
                        <span className="flex items-center gap-1">
                            <TagOutlined className="text-xs" />
                            <span>Voucher giảm giá</span>
                        </span>
                        <span className="font-bold">−{formatVnd(discountAmount)}</span>
                    </div>
                )}

                {/* Thông báo Freeship nếu đạt */}
                {isFreeship && (
                    <div className="rounded-3xl bg-emerald-50/90 border border-emerald-200/80 p-2 text-center text-xs font-semibold text-emerald-800 flex items-center justify-center gap-1.5">
                        <CheckCircleOutlined className="text-emerald-600" />
                        <span>Đơn hàng được ưu đãi Miễn phí vận chuyển!</span>
                    </div>
                )}

                {/* Tổng thanh toán */}
                <div className="mt-3 rounded-2xl bg-gradient-to-br from-sky-50/90 via-sky-50/60 to-orange-50/40 p-4 border border-sky-200/80 shadow-2xs">
                    <div className="flex items-baseline justify-between">
                        <div>
                            <span className="block text-xs font-bold text-slate-600 uppercase tracking-wide">
                                Tổng cộng thanh toán
                            </span>
                            <span className="text-[11px] text-slate-400">Đã bao gồm VAT & phí ship</span>
                        </div>
                        <span className="text-2xl font-black text-sky-900 tracking-tight">
                            {formatVnd(finalTotal)}
                        </span>
                    </div>
                </div>
            </div>

            {/* ── Nút Đặt hàng ── */}
            <button
                type="submit"
                disabled={submitting || !canSubmit}
                className={`mt-4 w-full rounded-2xl py-3.5 text-base font-extrabold shadow-md transition-all flex items-center justify-center gap-2 ${
                    canSubmit && !submitting
                        ? 'bg-gradient-to-r from-sky-800 via-sky-850 to-sky-900 hover:from-sky-900 hover:to-sky-950 text-white shadow-sky-900/25 hover:shadow-lg active:scale-[0.99] cursor-pointer'
                        : 'bg-slate-200 text-slate-400 cursor-not-allowed shadow-none'
                }`}
            >
                {submitting ? (
                    <>
                        <LoadingOutlined className="animate-spin text-lg" />
                        <span>Đang xử lý đặt hàng...</span>
                    </>
                ) : (
                    <>
                        <span>✅</span>
                        <span>Đặt hàng ngay</span>
                    </>
                )}
            </button>

            {/* ── Thông báo lỗi hoặc hướng dẫn ── */}
            {shippingError && (
                <div className="mt-2.5 rounded-3xl bg-red-50 border border-red-200 p-2.5 text-center text-xs font-semibold text-red-700">
                    <span>⛔ {shippingError}</span>
                </div>
            )}

            {!canSubmit && !submitting && !shippingError && (
                <p className="mt-2.5 text-center text-xs font-medium text-slate-400">
                    {addressTab === 'map' && !mapValid
                        ? 'Vui lòng điền đủ tên, SĐT và chọn địa chỉ trên bản đồ'
                        : 'Vui lòng chọn địa chỉ giao hàng để tiếp tục'}
                </p>
            )}

            {/* ── Reassurance badges ── */}
            <div className="mt-4 pt-3 border-t border-slate-100 flex items-center justify-center gap-4 text-[11px] font-medium text-slate-400">
                <span className="flex items-center gap-1">
                    <SafetyCertificateOutlined className="text-sky-700" /> An toàn & Bảo mật
                </span>
                <span>•</span>
                <span className="flex items-center gap-1">
                    <ThunderboltOutlined className="text-sky-700" /> Giao hàng nhanh
                </span>
            </div>
        </aside>
    )
}
