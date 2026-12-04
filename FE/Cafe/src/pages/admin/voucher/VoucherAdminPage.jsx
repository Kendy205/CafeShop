import { useEffect, useState, useCallback } from 'react'
import { useDispatch, useSelector } from 'react-redux'
import { Switch, Select, DatePicker } from 'antd'
import AdminTooltip from '../../../components/admin/common/AdminTooltip'
import {
    createAdminVoucher,
    getAdminVouchers,
    toggleAdminVoucher,
    updateAdminVoucher,
    deleteAdminVoucher,
} from '../../../redux/actions/admin/adminVoucherAction'
import { fetchAdminUsers } from '../../../redux/actions/admin/adminUserAction'
import AdminTable from '../../../components/admin/common/AdminTable'
import AdminPageBanner from '../../../components/admin/common/AdminPageBanner'
import AppSearchBox from '../../../components/common/AppSearchBox'
import VoucherFormModal from '../../../components/admin/VoucherAdmin/VoucherFormModal'
import {
    TagOutlined,
    PlusOutlined,
    EditOutlined,
    DeleteOutlined,
    SyncOutlined,
    ClearOutlined,
} from '@ant-design/icons'
import { formatVnd } from '../../../utils/helpers/format'
import {
    APPLY_TYPE_LABEL,
    DiscountType,
    VoucherTargetType,
    VoucherApplyType,
} from '../../../utils/constants/VoucherConstants'
import { AppToast, AppConfirm } from '../../../components/common/AppNotification'

const { RangePicker } = DatePicker

function formatVoucherDate(str) {
    if (!str) return '—'
    const d = new Date(str)
    return d.toLocaleDateString('vi-VN', {
        day: '2-digit',
        month: '2-digit',
        year: 'numeric',
    })
}

function checkVoucherValidity(startDate, endDate) {
    const now = new Date()
    const start = startDate ? new Date(startDate) : null
    const end = endDate ? new Date(endDate) : null

    if (start && now < start) {
        return { isNotStarted: true, isExpired: false }
    }
    if (end && now > end) {
        return { isNotStarted: false, isExpired: true }
    }
    return { isNotStarted: false, isExpired: false }
}

const VOUCHER_STATUS_TABS = [
    { key: 'ALL', label: 'Tất cả' },
    { key: 'ONGOING', label: '🟢 Đang diễn ra' },
    { key: 'UPCOMING', label: '⏳ Sắp diễn ra' },
    { key: 'EXPIRED', label: '⌛ Đã hết hạn' },
    { key: 'EXHAUSTED', label: '🚫 Hết lượt dùng' },
]

/**
 * VoucherAdminPage Component
 * Trang quản lý Khuyến mãi (Vouchers/Coupons) cho Admin.
 * Hỗ trợ bộ lọc nâng cao (Keyword, Status, TargetType, ApplyType, DiscountType, IsActive, Date Range, SortBy),
 * phân trang và bảng dữ liệu chuẩn AdminTable.
 */
export default function VoucherAdminPage() {
    const dispatch = useDispatch()
    const { items, total, loading, submitting, error } = useSelector((s) => s.admin.voucher)
    const { items: usersList, loading: usersLoading } = useSelector((s) => s.admin.user)

    // Modal state
    const [open, setOpen] = useState(false)
    const [editing, setEditing] = useState(null)

    // Filter states
    const [keyword, setKeyword] = useState('')
    const [status, setStatus] = useState('ALL')
    const [targetType, setTargetType] = useState('ALL')
    const [applyType, setApplyType] = useState('ALL')
    const [discountType, setDiscountType] = useState('ALL')
    const [isActive, setIsActive] = useState('ALL')
    const [sortBy, setSortBy] = useState('NEWEST')
    const [startDateRange, setStartDateRange] = useState(null)
    const [endDateRange, setEndDateRange] = useState(null)
    const [pageNumber, setPageNumber] = useState(1)

    const PAGE_SIZE = 10

    const fetchVouchers = useCallback(
        (page = pageNumber) => {
            const params = {
                pageNumber: page,
                pageSize: PAGE_SIZE,
                keyword: keyword.trim() || undefined,
                status: status !== 'ALL' ? status : undefined,
                targetType: targetType !== 'ALL' ? targetType : undefined,
                applyType: applyType !== 'ALL' ? applyType : undefined,
                discountType: discountType !== 'ALL' ? discountType : undefined,
                isActive: isActive !== 'ALL' ? isActive === 'true' : undefined,
                sortBy: sortBy || undefined,
                startDateFrom: startDateRange?.[0] ? startDateRange[0].format('YYYY-MM-DD') : undefined,
                startDateTo: startDateRange?.[1] ? startDateRange[1].format('YYYY-MM-DD') : undefined,
                endDateFrom: endDateRange?.[0] ? endDateRange[0].format('YYYY-MM-DD') : undefined,
                endDateTo: endDateRange?.[1] ? endDateRange[1].format('YYYY-MM-DD') : undefined,
            }
            dispatch(getAdminVouchers(params))
        },
        [
            dispatch,
            pageNumber,
            keyword,
            status,
            targetType,
            applyType,
            discountType,
            isActive,
            sortBy,
            startDateRange,
            endDateRange,
        ]
    )

    useEffect(() => {
        fetchVouchers(pageNumber)
    }, [fetchVouchers, pageNumber])

    useEffect(() => {
        // Fetch users for multi-select in VoucherFormModal
        dispatch(fetchAdminUsers({ pageSize: 1000 }))
    }, [dispatch])

    const handleResetFilters = () => {
        setKeyword('')
        setStatus('ALL')
        setTargetType('ALL')
        setApplyType('ALL')
        setDiscountType('ALL')
        setIsActive('ALL')
        setSortBy('NEWEST')
        setStartDateRange(null)
        setEndDateRange(null)
        setPageNumber(1)
    }

    const isFiltered = Boolean(
        keyword ||
        status !== 'ALL' ||
        targetType !== 'ALL' ||
        applyType !== 'ALL' ||
        discountType !== 'ALL' ||
        isActive !== 'ALL' ||
        sortBy !== 'NEWEST' ||
        startDateRange ||
        endDateRange
    )

    const handleSaveVoucher = async (body) => {
        const id = editing?.voucherId ?? editing?.id
        const result = editing
            ? await dispatch(updateAdminVoucher({ id, body }))
            : await dispatch(createAdminVoucher(body))

        if (
            createAdminVoucher.fulfilled.match(result) ||
            updateAdminVoucher.fulfilled.match(result)
        ) {
            AppToast.success(editing ? 'Đã cập nhật mã thành công' : 'Đã tạo mã mới thành công')
            setOpen(false)
            fetchVouchers(editing ? pageNumber : 1)
        }
    }

    const handleDeleteVoucher = (r) => {
        const id = r.voucherId ?? r.id
        AppConfirm({
            title: `Xác nhận xóa mã ${r.code}`,
            content: 'Hành động này không thể hoàn tác. Bạn có chắc chắn muốn xóa mã giảm giá này?',
            okText: 'Xóa',
            okType: 'danger',
            cancelText: 'Hủy',
            centered: true,
            onOk: async () => {
                const res = await dispatch(deleteAdminVoucher(id))
                if (deleteAdminVoucher.fulfilled.match(res)) {
                    AppToast.success(`Đã xóa mã ${r.code} thành công`)
                    fetchVouchers(pageNumber)
                }
            },
        })
    }

    const columns = [
        {
            key: 'code',
            title: 'Mã & Mô tả',
            render: (_, r) => (
                <div className="space-y-1">
                    <span className="font-mono text-sm font-black text-sky-700 bg-sky-50 px-2.5 py-1 rounded-lg border border-sky-200/80 inline-block tracking-wider">
                        {r.code}
                    </span>
                    <p className="text-xs text-slate-600 line-clamp-1 max-w-[200px]" title={r.description}>
                        {r.description || '—'}
                    </p>
                </div>
            ),
        },
        {
            key: 'target',
            title: 'Đối tượng & Loại',
            render: (_, r) => (
                <div className="flex flex-col gap-1 items-start">
                    <span
                        className={`px-2.5 py-0.5 rounded-full text-[11px] font-bold border ${
                            r.targetType === VoucherTargetType.USER
                                ? 'bg-purple-50 text-purple-700 border-purple-200'
                                : 'bg-slate-100 text-slate-700 border-slate-200'
                        }`}
                    >
                        {r.targetType === VoucherTargetType.USER ? '🎁 Tặng riêng User' : '🌐 Toàn hệ thống'}
                    </span>
                    <span className="px-2 py-0.5 rounded-md text-[11px] font-semibold bg-sky-50 text-sky-700 border border-sky-100">
                        {APPLY_TYPE_LABEL[r.applyType] || r.applyType}
                    </span>
                </div>
            ),
        },
        {
            key: 'value',
            title: 'Giá trị ưu đãi',
            render: (_, r) => {
                const isPercent = r.discountType === DiscountType.PERCENTAGE
                return (
                    <div className="space-y-0.5">
                        <div className="font-black text-slate-800 text-sm">
                            {isPercent ? `${r.discountValue}%` : formatVnd(r.discountValue)}
                        </div>
                        <div className="text-[11px] text-slate-500">
                            Đơn tối thiểu:{' '}
                            <span className="font-semibold text-slate-700">
                                {r.minOrderValue > 0 ? formatVnd(r.minOrderValue) : '0đ'}
                            </span>
                        </div>
                        {isPercent && r.maxDiscountAmount > 0 && (
                            <div className="text-[11px] text-slate-400">
                                Tối đa: <span className="font-medium text-slate-600">{formatVnd(r.maxDiscountAmount)}</span>
                            </div>
                        )}
                    </div>
                )
            },
        },
        {
            key: 'usage',
            title: 'Số lượt dùng',
            render: (_, r) => {
                if (r.targetType === VoucherTargetType.USER) {
                    const assignedCount = r.assignedUsersCount ?? r.userIds?.length ?? 0
                    const used = r.usedCount ?? 0
                    return (
                        <div className="space-y-1">
                            <span className="inline-flex items-center gap-1 font-bold text-xs text-purple-700 bg-purple-50 px-2 py-0.5 rounded-md border border-purple-200">
                                <span>{r.usageLimitPerUser || 1} lượt / người</span>
                            </span>
                            <div className="text-[11px] text-slate-500">
                                Được tặng: <strong className="text-slate-700">{assignedCount}</strong> khách
                            </div>
                            <div className="text-[11px] text-slate-400">
                                Đã dùng: <strong className="text-emerald-600">{used}</strong> lượt
                            </div>
                        </div>
                    )
                }

                const used = r.usedCount ?? 0
                const limit = r.usageLimit ?? 0
                const percent = limit > 0 ? Math.min(100, Math.round((used / limit) * 100)) : 0

                return (
                    <div className="space-y-1.5 min-w-[120px]">
                        <div className="flex items-center justify-between text-xs">
                            <span className="font-bold text-slate-800">
                                {used} / {limit}
                            </span>
                            <span className="text-[11px] font-semibold text-slate-400">{percent}%</span>
                        </div>
                        <div className="h-1.5 w-full rounded-full bg-slate-100 overflow-hidden">
                            <div
                                className="h-full bg-sky-500 rounded-full transition-all"
                                style={{ width: `${percent}%` }}
                            />
                        </div>
                        <span className="text-[10px] text-slate-400 block">Toàn hệ thống</span>
                    </div>
                )
            },
        },
        {
            key: 'duration',
            title: 'Thời gian hiệu lực',
            render: (_, r) => {
                const { isExpired, isNotStarted } = checkVoucherValidity(r.startDate, r.endDate)
                return (
                    <div className="space-y-1">
                        <div className={`text-xs font-semibold ${isExpired ? 'text-slate-400' : 'text-slate-700'}`}>
                            {formatVoucherDate(r.startDate)} — {formatVoucherDate(r.endDate)}
                        </div>
                        {isExpired && (
                            <span className="inline-block text-[10px] font-bold text-red-600 bg-red-50 border border-red-200/80 px-2 py-0.5 rounded-full">
                                Đã hết hạn
                            </span>
                        )}
                        {isNotStarted && (
                            <span className="inline-block text-[10px] font-bold text-amber-700 bg-amber-50 border border-amber-200/80 px-2 py-0.5 rounded-full">
                                Chưa bắt đầu
                            </span>
                        )}
                    </div>
                )
            },
        },
        {
            key: 'active',
            title: 'Trạng thái',
            align: 'center',
            render: (_, r) => {
                const id = r.voucherId ?? r.id
                const isAct = r.isActive !== false
                const { isExpired, isNotStarted } = checkVoucherValidity(r.startDate, r.endDate)
                const isExhausted = r.usageLimit > 0 && (r.usedCount ?? 0) >= r.usageLimit

                let statusLabel = 'Hoạt động'
                let statusColor = 'text-emerald-600'
                let switchChecked = isAct

                if (!isAct) {
                    statusLabel = 'Tạm dừng'
                    statusColor = 'text-slate-400'
                    switchChecked = false
                } else if (isExpired) {
                    statusLabel = 'Hết hạn'
                    statusColor = 'text-red-500'
                    switchChecked = false
                } else if (isExhausted) {
                    statusLabel = 'Hết lượt'
                    statusColor = 'text-rose-500'
                    switchChecked = isAct
                } else if (isNotStarted) {
                    statusLabel = 'Chưa bắt đầu'
                    statusColor = 'text-amber-600'
                    switchChecked = true
                }

                return (
                    <div className="flex flex-col items-center gap-1">
                        <Switch
                            checked={switchChecked}
                            disabled={isExpired}
                            onChange={async () => {
                                const result = await dispatch(toggleAdminVoucher(id))
                                if (toggleAdminVoucher.fulfilled.match(result)) {
                                    AppToast.success(`Đã ${!isAct ? 'kích hoạt' : 'tạm ngưng'} mã ${r.code}`)
                                    fetchVouchers(pageNumber)
                                }
                            }}
                            className={`custom-admin-switch ${
                                isExpired
                                    ? 'bg-slate-200 cursor-not-allowed opacity-60'
                                    : switchChecked
                                    ? 'bg-emerald-500'
                                    : 'bg-slate-300'
                            }`}
                        />
                        <span className={`text-[11px] font-bold ${statusColor}`}>{statusLabel}</span>
                    </div>
                )
            },
        },
        {
            key: 'actions',
            title: 'Hành động',
            align: 'center',
            render: (_, r) => (
                <div className="flex items-center justify-center gap-1.5 flex-wrap">
                    <AdminTooltip title="Chỉnh sửa voucher & cấu hình tặng user">
                        <button
                            type="button"
                            className="admin-action-btn admin-action-btn-edit cursor-pointer"
                            onClick={() => {
                                setEditing(r)
                                setOpen(true)
                            }}
                        >
                            <EditOutlined />
                            <span>Sửa</span>
                        </button>
                    </AdminTooltip>

                    <AdminTooltip title="Xóa voucher này">
                        <button
                            type="button"
                            className="admin-action-btn text-red-600 hover:bg-red-50 hover:border-red-200 cursor-pointer"
                            onClick={() => handleDeleteVoucher(r)}
                        >
                            <DeleteOutlined />
                            <span>Xóa</span>
                        </button>
                    </AdminTooltip>
                </div>
            ),
        },
    ]

    return (
        <div className="space-y-6">
            {/* Header Banner */}
            <AdminPageBanner
                badge="Khuyến Mãi & Tri Ân Khách Hàng"
                title="Mã Giảm Giá (Voucher)"
                description="Tạo và quản lý các chương trình ưu đãi giảm giá, chiết khấu theo %, tặng mã trực tiếp cho khách hàng."
                icon={<TagOutlined className="text-amber-400 text-xl" />}
                extra={
                    <div className="flex items-center gap-2">
                        <button
                            type="button"
                            onClick={() => fetchVouchers(pageNumber)}
                            className="flex items-center gap-2 rounded-2xl bg-white/10 hover:bg-white/20 border border-white/20 px-4 py-2.5 text-xs font-bold text-white transition-all cursor-pointer backdrop-blur-md shadow-xs active:scale-95"
                            title="Tải lại danh sách"
                        >
                            <SyncOutlined spin={loading} className="text-sky-300" />
                            <span>Làm mới</span>
                        </button>
                        <button
                            type="button"
                            className="flex items-center gap-2 rounded-2xl bg-sky-500 hover:bg-sky-400 px-5 py-2.5 text-xs font-black text-white shadow-lg shadow-sky-500/30 transition-all cursor-pointer active:scale-95"
                            onClick={() => {
                                setEditing(null)
                                setOpen(true)
                            }}
                        >
                            <PlusOutlined />
                            <span>Tạo mã mới</span>
                        </button>
                    </div>
                }
                stats={
                    <div className="inline-flex items-center gap-2 bg-white/10 backdrop-blur-md px-4 py-2 rounded-2xl border border-white/15 text-xs">
                        <span className="text-slate-300 font-medium">Tổng số voucher:</span>
                        <strong className="text-white text-sm font-black">{total}</strong>
                    </div>
                }
            />

            {/* Error notice */}
            {error && (
                <div className="rounded-2xl border border-red-200 bg-red-50 p-4 text-center text-xs text-red-600">
                    ⚠️ {error}
                </div>
            )}

            {/* Filter Toolbar */}
            <div className="space-y-3 bg-white/80 backdrop-blur-xl p-4 sm:p-5 rounded-[24px] border border-black/[0.06] shadow-apple">
                {/* Status Tabs */}
                <div className="flex items-center gap-1.5 overflow-x-auto no-scrollbar pb-1">
                    {VOUCHER_STATUS_TABS.map((tab) => {
                        const isSelected = status === tab.key
                        return (
                            <button
                                key={tab.key}
                                type="button"
                                onClick={() => {
                                    setStatus(tab.key)
                                    setPageNumber(1)
                                }}
                                className={`shrink-0 rounded-2xl px-3.5 py-1.5 text-xs font-bold transition-all cursor-pointer whitespace-nowrap ${
                                    isSelected
                                        ? 'bg-sky-600 text-white shadow-sm shadow-sky-600/30 scale-[1.02]'
                                        : 'bg-black/[0.04] text-slate-700 hover:bg-black/[0.08] border border-black/[0.04]'
                                }`}
                            >
                                {tab.label}
                            </button>
                        )
                    })}
                </div>

                {/* Main Filter Controls */}
                <div className="flex flex-wrap items-center gap-3">
                    {/* Search by Code/Description */}
                    <AppSearchBox
                        initialValue={keyword}
                        placeholder="Tìm theo mã hoặc mô tả voucher..."
                        onSearch={(val) => {
                            setKeyword(val)
                            setPageNumber(1)
                        }}
                        className="flex-1 min-w-[220px] max-w-sm"
                    />

                    {/* Target Type */}
                    <Select
                        value={targetType}
                        onChange={(val) => {
                            setTargetType(val)
                            setPageNumber(1)
                        }}
                        className="apple-select min-w-[150px]"
                        popupClassName="apple-select-dropdown"
                        options={[
                            { value: 'ALL', label: 'Tất cả đối tượng' },
                            { value: VoucherTargetType.PUBLIC, label: '🌐 Toàn hệ thống' },
                            { value: VoucherTargetType.USER, label: '🎁 Tặng riêng User' },
                        ]}
                    />

                    {/* Apply Type */}
                    <Select
                        value={applyType}
                        onChange={(val) => {
                            setApplyType(val)
                            setPageNumber(1)
                        }}
                        className="apple-select min-w-[155px]"
                        popupClassName="apple-select-dropdown"
                        options={[
                            { value: 'ALL', label: 'Tất cả loại áp dụng' },
                            { value: VoucherApplyType.ORDER, label: '🛒 Giảm tiền món' },
                            { value: VoucherApplyType.SHIPPING, label: '🚚 Giảm phí ship' },
                        ]}
                    />

                    {/* Discount Type */}
                    <Select
                        value={discountType}
                        onChange={(val) => {
                            setDiscountType(val)
                            setPageNumber(1)
                        }}
                        className="apple-select min-w-[150px]"
                        popupClassName="apple-select-dropdown"
                        options={[
                            { value: 'ALL', label: 'Tất cả hình thức' },
                            { value: DiscountType.PERCENTAGE, label: '📊 Giảm theo %' },
                            { value: DiscountType.FIXED, label: '💵 Giảm số tiền' },
                        ]}
                    />

                    {/* Is Active */}
                    <Select
                        value={isActive}
                        onChange={(val) => {
                            setIsActive(val)
                            setPageNumber(1)
                        }}
                        className="apple-select min-w-[145px]"
                        popupClassName="apple-select-dropdown"
                        options={[
                            { value: 'ALL', label: 'Tất cả trạng thái' },
                            { value: 'true', label: '🟢 Đang bật' },
                            { value: 'false', label: '⚫ Tạm ngưng' },
                        ]}
                    />

                    {/* Sort By */}
                    <Select
                        value={sortBy}
                        onChange={(val) => {
                            setSortBy(val)
                            setPageNumber(1)
                        }}
                        className="apple-select min-w-[165px]"
                        popupClassName="apple-select-dropdown"
                        options={[
                            { value: 'NEWEST', label: '⚡ Mới nhất' },
                            { value: 'OLDEST', label: '📅 Cũ nhất' },
                            { value: 'ENDING_SOON', label: '⏳ Sắp hết hạn trước' },
                            { value: 'DISCOUNT_DESC', label: '💰 Mức giảm cao nhất' },
                            { value: 'USAGE_DESC', label: '🔥 Lượt dùng nhiều nhất' },
                        ]}
                    />
                </div>

                {/* Date Filters Row */}
                <div className="flex flex-wrap items-center justify-between gap-3 pt-2 border-t border-slate-100">
                    <div className="flex flex-wrap items-center gap-3">
                        <div className="flex items-center gap-1.5 text-xs text-slate-500">
                            <span className="font-semibold text-slate-600">Ngày BĐ:</span>
                            <RangePicker
                                value={startDateRange}
                                onChange={(val) => {
                                    setStartDateRange(val)
                                    setPageNumber(1)
                                }}
                                format="DD/MM/YYYY"
                                placeholder={['Từ ngày', 'Đến ngày']}
                                className="rounded-xl border-slate-200 text-xs"
                                allowClear
                            />
                        </div>

                        <div className="flex items-center gap-1.5 text-xs text-slate-500">
                            <span className="font-semibold text-slate-600">Hạn KT:</span>
                            <RangePicker
                                value={endDateRange}
                                onChange={(val) => {
                                    setEndDateRange(val)
                                    setPageNumber(1)
                                }}
                                format="DD/MM/YYYY"
                                placeholder={['Từ ngày', 'Đến ngày']}
                                className="rounded-xl border-slate-200 text-xs"
                                allowClear
                            />
                        </div>
                    </div>

                    {isFiltered && (
                        <button
                            type="button"
                            onClick={handleResetFilters}
                            className="flex items-center gap-1.5 h-[34px] px-3.5 rounded-xl text-xs font-semibold text-slate-500 hover:text-slate-800 hover:bg-slate-100 transition-all cursor-pointer"
                        >
                            <ClearOutlined />
                            <span>Đặt lại bộ lọc</span>
                        </button>
                    )}
                </div>
            </div>

            {/* Admin Table */}
            <AdminTable
                columns={columns}
                dataSource={items}
                rowKey={(r) => r.voucherId || r.id}
                loading={loading}
                currentPage={pageNumber}
                pageSize={PAGE_SIZE}
                totalItems={total}
                onPageChange={(p) => setPageNumber(p)}
                emptyText="Không tìm thấy mã giảm giá nào phù hợp"
            />

            {/* Modal Tạo/Sửa Voucher */}
            <VoucherFormModal
                open={open}
                editing={editing}
                onClose={() => setOpen(false)}
                onSubmit={handleSaveVoucher}
                submitting={submitting}
                usersList={usersList}
                usersLoading={usersLoading}
            />
        </div>
    )
}
