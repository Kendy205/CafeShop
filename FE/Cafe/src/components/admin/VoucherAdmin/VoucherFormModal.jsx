import React from 'react'
import { Modal } from 'antd'
import { Formik, Form, Field } from 'formik'
import * as Yup from 'yup'
import {
    TagOutlined,
    CloseOutlined,
    CalendarOutlined,
    DollarOutlined,
    ThunderboltOutlined,
    GiftOutlined,
} from '@ant-design/icons'
import {
    DiscountType,
    VoucherTargetType,
    VoucherApplyType,
} from '../../../utils/constants/VoucherConstants'

const getVoucherValidationSchema = (isUpdate = false) =>
    Yup.object({
        code: Yup.string()
            .trim()
            .required('Mã voucher không được để trống!'),
        description: Yup.string().required('Vui lòng nhập mô tả chương trình'),
        targetType: Yup.string()
            .oneOf(
                [VoucherTargetType.PUBLIC, VoucherTargetType.USER],
                'Đối tượng áp dụng không hợp lệ! Chỉ chấp nhận PUBLIC hoặc USER.'
            )
            .required('Vui lòng chọn đối tượng áp dụng'),
        applyType: Yup.string()
            .oneOf(
                [VoucherApplyType.ORDER, VoucherApplyType.SHIPPING],
                'Loại áp dụng không hợp lệ! Chỉ chấp nhận ORDER hoặc SHIPPING.'
            )
            .required('Vui lòng chọn loại áp dụng'),
        discountType: Yup.string()
            .oneOf(
                [DiscountType.FIXED, DiscountType.PERCENTAGE],
                'Loại giảm giá không hợp lệ! Chỉ chấp nhận FIXED hoặc PERCENTAGE.'
            )
            .required('Vui lòng chọn loại giảm giá'),
        discountValue: Yup.number()
            .typeError('Giá trị giảm phải là số hợp lệ')
            .required('Nhập giá trị giảm')
            .test('validate-discount-value', function (value) {
                const { discountType, minOrderValue } = this.parent
                const num = Number(value)
                const isPercentage = String(discountType).toUpperCase() === DiscountType.PERCENTAGE
                const isFixed = String(discountType).toUpperCase() === DiscountType.FIXED

                if (isPercentage) {
                    if (num <= 0 || num > 100) {
                        return this.createError({
                            message: 'Giá trị giảm theo phần trăm phải lớn hơn 0% và không vượt quá 100%!',
                        })
                    }
                } else if (isFixed) {
                    if (num <= 0) {
                        return this.createError({
                            message: 'Giá trị tiền giảm cố định phải lớn hơn 0 VNĐ!',
                        })
                    }
                    const minOrder = Number(minOrderValue || 0)
                    if (minOrder > 0 && num > minOrder) {
                        return this.createError({
                            message: 'Mức giảm tiền cố định không được vượt quá giá trị đơn hàng tối thiểu!',
                        })
                    }
                }
                return true
            }),
        minOrderValue: Yup.number()
            .typeError('Đơn hàng tối thiểu phải là số hợp lệ')
            .min(0, 'Giá trị đơn hàng tối thiểu không hợp lệ!')
            .nullable(),
        maxDiscountAmount: Yup.number()
            .typeError('Mức giảm tối đa phải là số hợp lệ')
            .test('validate-max-discount', 'Mức giảm tối đa không hợp lệ!', function (value) {
                const { discountType } = this.parent
                const isPercentage = String(discountType).toUpperCase() === DiscountType.PERCENTAGE
                if (isPercentage && value != null && value !== '') {
                    if (Number(value) < 0) return false
                }
                return true
            })
            .nullable(),
        startDate: Yup.string()
            .required('Chọn ngày bắt đầu')
            .test('not-in-past', 'Ngày bắt đầu không được ở trong quá khứ!', function (value) {
                if (!value) return true
                return new Date(value).getTime() >= Date.now() - 60000
            }),
        endDate: Yup.string()
            .required('Chọn ngày kết thúc')
            .test('is-after-start', 'Ngày kết thúc phải lớn hơn ngày bắt đầu!', function (value) {
                const { startDate } = this.parent
                if (!startDate || !value) return true
                return new Date(value).getTime() > new Date(startDate).getTime()
            })
            .test('not-in-past', 'Ngày kết thúc không được ở trong quá khứ!', function (value) {
                if (!value) return true
                return new Date(value).getTime() > Date.now()
            }),
        usageLimit: Yup.number().when('targetType', {
            is: VoucherTargetType.PUBLIC,
            then: (s) =>
                s
                    .typeError('Lượt dùng phải là số hợp lệ')
                    .min(1, 'Tổng lượt sử dụng toàn hệ thống phải từ 1 trở lên!')
                    .required('Tổng lượt sử dụng toàn hệ thống phải từ 1 trở lên!'),
            otherwise: (s) => s.nullable(),
        }),
        usageLimitPerUser: Yup.number().when('targetType', {
            is: VoucherTargetType.USER,
            then: (s) =>
                s
                    .typeError('Lượt dùng mỗi người phải là số hợp lệ')
                    .min(1, 'Số lượt sử dụng cho mỗi người dùng phải từ 1 trở lên!')
                    .required('Số lượt sử dụng cho mỗi người dùng phải từ 1 trở lên!'),
            otherwise: (s) => s.nullable(),
        }),
        userIds: Yup.array().when('targetType', {
            is: VoucherTargetType.USER,
            then: (s) => s.min(1, 'Vui lòng chọn ít nhất một người dùng để tặng mã giảm giá cá nhân!'),
            otherwise: (s) => s.nullable(),
        }),
    })

function toInputDate(value) {
    if (!value) return ''
    return String(value).slice(0, 16)
}

function getNowInputDate() {
    const now = new Date()
    const pad = (n) => String(n).padStart(2, '0')
    return `${now.getFullYear()}-${pad(now.getMonth() + 1)}-${pad(now.getDate())}T${pad(now.getHours())}:${pad(now.getMinutes())}`
}

function toPayload(values, isEditing) {
    const isUserTarget = values.targetType === VoucherTargetType.USER
    const payload = {
        code: values.code.trim().toUpperCase(),
        description: values.description || '',
        targetType: values.targetType,
        applyType: values.applyType,
        discountType: values.discountType,
        discountValue: Number(values.discountValue),
        minOrderValue: Number(values.minOrderValue || 0),
        maxDiscountAmount: Number(values.maxDiscountAmount || 0),
        startDate: values.startDate.length === 16 ? `${values.startDate}:00` : values.startDate,
        endDate: values.endDate.length === 16 ? `${values.endDate}:00` : values.endDate,
    }

    if (isUserTarget) {
        payload.usageLimitPerUser = Number(values.usageLimitPerUser || 1)
        payload.userIds = (values.userIds || []).map(Number)
    } else {
        payload.usageLimit = Number(values.usageLimit || 1)
    }

    if (isEditing) {
        payload.isActive = values.isActive !== false
    }

    return payload
}

/**
 * VoucherFormModal Component
 * Modal dùng để thêm mới hoặc chỉnh sửa thông tin một Voucher (Mã giảm giá).
 * Hỗ trợ tạo voucher PUBLIC (toàn hệ thống) hoặc USER (tặng riêng danh sách khách hàng).
 */
export default function VoucherFormModal({
    open,
    editing,
    onClose,
    onSubmit,
    submitting = false,
    usersList = [],
    usersLoading = false,
}) {
    const [userSearchKeyword, setUserSearchKeyword] = React.useState('')

    const emptyValues = {
        code: '',
        description: '',
        targetType: VoucherTargetType.PUBLIC,
        applyType: VoucherApplyType.ORDER,
        discountType: DiscountType.FIXED,
        discountValue: 15000,
        minOrderValue: 50000,
        maxDiscountAmount: 15000,
        startDate: '',
        endDate: '',
        usageLimit: 100,
        usageLimitPerUser: 1,
        userIds: [],
        isActive: true,
    }

    const initialValues = editing
        ? {
              code: editing.code || '',
              description: editing.description || '',
              targetType: editing.targetType || VoucherTargetType.PUBLIC,
              applyType: editing.applyType || VoucherApplyType.ORDER,
              discountType: editing.discountType || DiscountType.FIXED,
              discountValue: editing.discountValue ?? 0,
              minOrderValue: editing.minOrderValue ?? 0,
              maxDiscountAmount: editing.maxDiscountAmount ?? 0,
              startDate: toInputDate(editing.startDate),
              endDate: toInputDate(editing.endDate),
              usageLimit: editing.usageLimit ?? 100,
              usageLimitPerUser: editing.usageLimitPerUser ?? 1,
              userIds: editing.userIds || [],
              isActive: editing.isActive !== false,
          }
        : emptyValues

    const validationSchema = React.useMemo(() => getVoucherValidationSchema(Boolean(editing)), [editing])

    const handleSubmit = (values) => {
        const payload = toPayload(values, Boolean(editing))
        onSubmit(payload)
    }

    return (
        <Modal
            open={open}
            onCancel={onClose}
            footer={null}
            closeIcon={false}
            centered
            width={740}
            destroyOnClose
            styles={{
                content: {
                    padding: 0,
                    borderRadius: '28px',
                    overflow: 'hidden',
                    boxShadow: '0 25px 50px -12px rgba(14, 165, 233, 0.25)',
                    border: '1px solid rgba(14, 165, 233, 0.2)',
                },
            }}
        >
            {/* Header Banner */}
            <div className="relative overflow-hidden bg-gradient-to-r from-slate-900 via-sky-950 to-indigo-950 px-5 py-4 text-white">
                <div className="absolute -right-10 -top-10 h-40 w-40 rounded-full bg-sky-500/20 blur-3xl pointer-events-none" />
                <div className="absolute left-1/3 -bottom-10 h-32 w-32 rounded-full bg-indigo-500/20 blur-2xl pointer-events-none" />

                <div className="relative z-10 flex items-start justify-between gap-4">
                    <div className="flex items-center gap-3">
                        <div className="flex h-11 w-11 items-center justify-center rounded-2xl bg-gradient-to-tr from-sky-500 to-indigo-600 text-white shadow-lg shadow-sky-500/30">
                            <TagOutlined className="text-xl" />
                        </div>
                        <div>
                            <div className="inline-flex items-center gap-1.5 rounded-full border border-sky-400/30 bg-sky-500/20 px-2.5 py-0.5 text-[10px] font-bold text-sky-300">
                                <span>{editing ? 'Chỉnh Sửa Mã' : 'Tạo Mới Voucher'}</span>
                            </div>
                            <h3 className="mt-0.5 text-base sm:text-lg font-black tracking-tight text-white">
                                {editing ? `Cập Nhật Mã: ${editing.code}` : 'Tạo Mã Giảm Giá Mới'}
                            </h3>
                            <p className="text-[11px] text-sky-200/80">
                                {editing
                                    ? 'Cập nhật lại giá trị khuyến mãi, thời hạn hoặc giới hạn lượt dùng.'
                                    : 'Thiết lập mã khuyến mãi mới để thu hút khách hàng.'}
                            </p>
                        </div>
                    </div>

                    <button
                        type="button"
                        onClick={onClose}
                        className="flex h-8 w-8 items-center justify-center rounded-full bg-white/10 text-white/70 transition-all hover:bg-white/20 hover:text-white cursor-pointer"
                        title="Đóng"
                    >
                        <CloseOutlined className="text-xs" />
                    </button>
                </div>
            </div>

            {/* Formik */}
            <Formik
                initialValues={initialValues}
                validationSchema={validationSchema}
                onSubmit={handleSubmit}
                enableReinitialize
            >
                {({ values, errors, touched, setFieldValue }) => {
                    const minNow = getNowInputDate()
                    const minEndDate = values.startDate && values.startDate > minNow ? values.startDate : minNow
                    return (
                    <Form className="flex flex-col">
                        <div className="space-y-3.5 px-5 py-4 max-h-[78vh] overflow-y-auto">
                            {/* 1. Mã Voucher & Mô tả */}
                            <div className="space-y-3">
                                <div className="grid grid-cols-1 md:grid-cols-3 gap-3.5">
                                    <div className="md:col-span-1">
                                        <label className="block text-xs font-black uppercase tracking-wider text-slate-700 mb-1.5">
                                            Mã Voucher <span className="text-red-500">*</span>
                                        </label>
                                        <div className="relative">
                                            <Field
                                                name="code"
                                                placeholder="VD: GIAM20K"
                                                className="w-full rounded-2xl border border-slate-200 bg-slate-50/60 px-3.5 py-2.5 font-mono text-sm font-black text-sky-700 tracking-wider uppercase outline-none transition focus:border-sky-500 focus:bg-white focus:ring-2 focus:ring-sky-200"
                                            />
                                        </div>
                                        {touched.code && errors.code && (
                                            <p className="mt-1 text-xs font-medium text-red-500">{errors.code}</p>
                                        )}
                                    </div>

                                    <div className="md:col-span-2">
                                        <label className="block text-xs font-black uppercase tracking-wider text-slate-700 mb-1.5">
                                            Mô Tả Chương Trình <span className="text-red-500">*</span>
                                        </label>
                                        <Field
                                            name="description"
                                            placeholder="VD: Quà tri ân khách hàng giảm 20k cho đơn từ 100k..."
                                            className="w-full rounded-2xl border border-slate-200 bg-slate-50/60 px-3.5 py-2.5 text-sm font-medium text-slate-800 outline-none transition focus:border-sky-500 focus:bg-white focus:ring-2 focus:ring-sky-200"
                                        />
                                        {touched.description && errors.description && (
                                            <p className="mt-1 text-xs font-medium text-red-500">{errors.description}</p>
                                        )}
                                    </div>
                                </div>
                            </div>

                            {/* 2. Đối tượng & Loại Áp Dụng */}
                            <div className="grid grid-cols-1 md:grid-cols-2 gap-3.5">
                                <div>
                                    <label className="block text-xs font-black uppercase tracking-wider text-slate-700 mb-1.5">
                                        Đối Tượng Áp Dụng
                                    </label>
                                    <Field
                                        as="select"
                                        name="targetType"
                                        className="w-full rounded-2xl border border-slate-200 bg-slate-50/60 px-3.5 py-2.5 text-xs font-bold text-slate-800 outline-none transition focus:border-sky-500 focus:bg-white focus:ring-2 focus:ring-sky-200 cursor-pointer"
                                    >
                                        <option value={VoucherTargetType.PUBLIC}>
                                            🌐 Ưu đãi chung (Ai cũng dùng được)
                                        </option>
                                        <option value={VoucherTargetType.USER}>
                                            🎁 Dành riêng cho bạn (Tặng tài khoản)
                                        </option>
                                    </Field>
                                </div>

                                <div>
                                    <label className="block text-xs font-black uppercase tracking-wider text-slate-700 mb-1.5">
                                        Loại Áp Dụng
                                    </label>
                                    <Field
                                        as="select"
                                        name="applyType"
                                        className="w-full rounded-2xl border border-slate-200 bg-slate-50/60 px-3.5 py-2.5 text-xs font-bold text-slate-800 outline-none transition focus:border-sky-500 focus:bg-white focus:ring-2 focus:ring-sky-200 cursor-pointer"
                                    >
                                        <option value={VoucherApplyType.ORDER}>
                                            🛒 Giảm tiền món trong đơn hàng
                                        </option>
                                        <option value={VoucherApplyType.SHIPPING}>
                                            🚚 Giảm phí vận chuyển (Freeship)
                                        </option>
                                    </Field>
                                </div>
                            </div>

                            {/* 3. Khung Giá Trị & Mức Chiết Khấu */}
                            <div className="rounded-2xl border border-sky-100 bg-gradient-to-br from-sky-50/40 via-indigo-50/20 to-slate-50/50 p-4 space-y-3.5">
                                <div className="flex items-center gap-2 text-xs font-black uppercase tracking-wider text-sky-800 border-b border-sky-100/80 pb-2">
                                    <DollarOutlined className="text-sky-600" />
                                    <span>Cấu Hình Giá Trị Khuyến Mãi</span>
                                </div>

                            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                                <div>
                                    <label className="block text-xs font-bold text-slate-700 mb-1.5">
                                        Loại Giảm Giá
                                    </label>
                                    <Field
                                        as="select"
                                        name="discountType"
                                        onChange={(e) => {
                                            const newType = e.target.value
                                            setFieldValue('discountType', newType)
                                            if (newType === DiscountType.PERCENTAGE && Number(values.discountValue) > 100) {
                                                setFieldValue('discountValue', 10)
                                            } else if (newType === DiscountType.FIXED && Number(values.discountValue) <= 100) {
                                                setFieldValue('discountValue', 15000)
                                            }
                                        }}
                                        className="w-full rounded-xl border border-slate-200 bg-white px-3 py-2 text-xs font-bold text-slate-800 outline-none transition focus:border-sky-500 focus:ring-2 focus:ring-sky-200 cursor-pointer"
                                    >
                                        <option value={DiscountType.FIXED}>💵 Số tiền cố định (VNĐ)</option>
                                        <option value={DiscountType.PERCENTAGE}>🏷️ Theo phần trăm (%)</option>
                                    </Field>
                                </div>

                                <div>
                                    <label className="block text-xs font-bold text-slate-700 mb-1.5">
                                        Giá Trị Giảm {values.discountType === DiscountType.PERCENTAGE ? '(%)' : '(VNĐ)'}
                                    </label>
                                    <div className="relative">
                                        <Field
                                            name="discountValue"
                                            type="number"
                                            min="0"
                                            className="w-full rounded-xl border border-slate-200 bg-white px-3 py-2 font-mono text-sm font-bold text-slate-800 outline-none transition focus:border-sky-500 focus:ring-2 focus:ring-sky-200"
                                        />
                                        <span className="absolute right-3 top-2 text-xs font-bold text-slate-400 pointer-events-none">
                                            {values.discountType === DiscountType.PERCENTAGE ? '%' : 'đ'}
                                        </span>
                                    </div>
                                    {touched.discountValue && errors.discountValue && (
                                        <p className="mt-1 text-xs font-medium text-red-500">{errors.discountValue}</p>
                                    )}
                                </div>
                            </div>

                            <div className="grid grid-cols-1 md:grid-cols-2 gap-4 pt-1">
                                <div>
                                    <label className="block text-xs font-bold text-slate-700 mb-1.5">
                                        Đơn Hàng Tối Thiểu (VNĐ)
                                    </label>
                                    <div className="relative">
                                        <Field
                                            name="minOrderValue"
                                            type="number"
                                            min="0"
                                            step="1000"
                                            className="w-full rounded-xl border border-slate-200 bg-white px-3 py-2 font-mono text-sm font-bold text-slate-800 outline-none transition focus:border-sky-500 focus:ring-2 focus:ring-sky-200"
                                        />
                                        <span className="absolute right-3 top-2 text-xs font-bold text-slate-400 pointer-events-none">
                                            đ
                                        </span>
                                    </div>
                                    {touched.minOrderValue && errors.minOrderValue && (
                                        <p className="mt-1 text-xs font-medium text-red-500">{errors.minOrderValue}</p>
                                    )}
                                </div>

                                <div>
                                    <label className="block text-xs font-bold text-slate-700 mb-1.5">
                                        Mức Giảm Tối Đa (VNĐ)
                                    </label>
                                    <div className="relative">
                                        <Field
                                            name="maxDiscountAmount"
                                            type="number"
                                            min="0"
                                            step="1000"
                                            className="w-full rounded-xl border border-slate-200 bg-white px-3 py-2 font-mono text-sm font-bold text-slate-800 outline-none transition focus:border-sky-500 focus:ring-2 focus:ring-sky-200"
                                        />
                                        <span className="absolute right-3 top-2 text-xs font-bold text-slate-400 pointer-events-none">
                                            đ
                                        </span>
                                    </div>
                                    {touched.maxDiscountAmount && errors.maxDiscountAmount && (
                                        <p className="mt-1 text-xs font-medium text-red-500">{errors.maxDiscountAmount}</p>
                                    )}
                                </div>
                            </div>
                        </div>

                        {/* 4. Thời Gian Áp Dụng */}
                        <div className="space-y-3.5">
                            <div className="flex items-center gap-2 text-xs font-black uppercase tracking-wider text-slate-700">
                                <CalendarOutlined className="text-amber-500" />
                                <span>Thời Gian Hiệu Lực</span>
                            </div>

                            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                                <div>
                                    <label className="block text-xs font-bold text-slate-700 mb-1.5">
                                        Bắt Đầu <span className="text-red-500">*</span>
                                    </label>
                                    <Field
                                        name="startDate"
                                        type="datetime-local"
                                        min={minNow}
                                        className="w-full rounded-2xl border border-slate-200 bg-slate-50/60 px-3 py-2 text-xs font-bold text-slate-800 outline-none transition focus:border-sky-500 focus:bg-white focus:ring-2 focus:ring-sky-200"
                                    />
                                    {touched.startDate && errors.startDate && (
                                        <p className="mt-1 text-xs font-medium text-red-500">{errors.startDate}</p>
                                    )}
                                </div>

                                <div>
                                    <label className="block text-xs font-bold text-slate-700 mb-1.5">
                                        Kết Thúc <span className="text-red-500">*</span>
                                    </label>
                                    <Field
                                        name="endDate"
                                        type="datetime-local"
                                        min={minEndDate}
                                        className="w-full rounded-2xl border border-slate-200 bg-slate-50/60 px-3 py-2 text-xs font-bold text-slate-800 outline-none transition focus:border-sky-500 focus:bg-white focus:ring-2 focus:ring-sky-200"
                                    />
                                    {touched.endDate && errors.endDate && (
                                        <p className="mt-1 text-xs font-medium text-red-500">{errors.endDate}</p>
                                    )}
                                </div>
                            </div>
                        </div>

                        {/* 5. Cấu hình Lượt Dùng theo Đối Tượng */}
                        {values.targetType === VoucherTargetType.USER ? (
                            /* Cấu hình cho Voucher Tặng Riêng Khách Hàng (USER) */
                            <div className="rounded-2xl border border-purple-200/80 bg-gradient-to-br from-purple-50/50 via-indigo-50/30 to-slate-50/50 p-4 space-y-4">
                                <div className="flex items-center justify-between border-b border-purple-100/80 pb-2">
                                    <div className="flex items-center gap-2 text-xs font-black uppercase tracking-wider text-purple-900">
                                        <GiftOutlined className="text-purple-600" />
                                        <span>Cấu Hình Tặng Riêng Khách Hàng</span>
                                    </div>
                                    <span className="text-[11px] font-bold text-purple-700 bg-purple-100 px-2.5 py-0.5 rounded-full border border-purple-200/60">
                                        🎁 Tặng vào tài khoản cá nhân
                                    </span>
                                </div>

                                {/* Số lượt mỗi người được dùng */}
                                <div>
                                    <label className="block text-xs font-bold text-slate-700 mb-1.5">
                                        Số Lượt Mỗi Tài Khoản Được Dùng <span className="text-red-500">*</span>
                                    </label>
                                    <div className="flex items-center gap-3">
                                        <Field
                                            name="usageLimitPerUser"
                                            type="number"
                                            min="1"
                                            className="w-28 rounded-xl border border-slate-200 bg-white px-3 py-2 text-center font-mono text-sm font-black text-slate-800 outline-none transition focus:border-purple-500 focus:ring-2 focus:ring-purple-200"
                                        />
                                        <div className="flex items-center gap-1.5 flex-wrap">
                                            {[1, 2, 3, 5, 10].map((limit) => {
                                                const isActive = Number(values.usageLimitPerUser) === limit
                                                return (
                                                    <button
                                                        key={limit}
                                                        type="button"
                                                        onClick={() => setFieldValue('usageLimitPerUser', limit)}
                                                        className={`rounded-xl px-2.5 py-1 text-xs font-bold transition-all cursor-pointer ${
                                                            isActive
                                                                ? 'bg-purple-600 text-white shadow-xs'
                                                                : 'bg-white text-slate-600 hover:bg-slate-100 border border-slate-200/80'
                                                        }`}
                                                    >
                                                        {limit} lượt
                                                    </button>
                                                )
                                            })}
                                        </div>
                                    </div>
                                    {touched.usageLimitPerUser && errors.usageLimitPerUser && (
                                        <p className="mt-1 text-xs font-medium text-red-500">{errors.usageLimitPerUser}</p>
                                    )}
                                </div>

                                {/* Danh sách người dùng được tặng (Dạng khung cuộn Checkbox trực quan) */}
                                <div className="space-y-2.5">
                                    <div className="flex items-center justify-between">
                                        <label className="text-xs font-bold text-slate-700 flex items-center gap-1.5">
                                            <span>Danh Sách Khách Hàng Nhận Mã</span>
                                            <span className="inline-flex items-center px-2 py-0.5 rounded-full text-[11px] font-black bg-purple-100 text-purple-700 border border-purple-200">
                                                {values.userIds?.length || 0} / {usersList.length} đã chọn
                                            </span>
                                            <span className="text-red-500">*</span>
                                        </label>
                                        <div className="flex items-center gap-2">
                                            <button
                                                type="button"
                                                onClick={() => {
                                                    const allIds = usersList.map((u) => u.userId || u.id).filter(Boolean)
                                                    setFieldValue('userIds', allIds)
                                                }}
                                                className="text-[11px] font-bold text-purple-600 hover:text-purple-800 cursor-pointer bg-white px-2.5 py-1 rounded-lg border border-purple-200 hover:border-purple-300 shadow-2xs transition active:scale-95"
                                            >
                                                Chọn tất cả ({usersList.length})
                                            </button>
                                            <button
                                                type="button"
                                                onClick={() => setFieldValue('userIds', [])}
                                                className="text-[11px] font-bold text-slate-500 hover:text-slate-700 cursor-pointer bg-white px-2.5 py-1 rounded-lg border border-slate-200 hover:border-slate-300 shadow-2xs transition active:scale-95"
                                            >
                                                Bỏ chọn
                                            </button>
                                        </div>
                                    </div>

                                    {/* Ô tìm kiếm nhanh */}
                                    <div className="relative">
                                        <input
                                            type="text"
                                            value={userSearchKeyword}
                                            onChange={(e) => setUserSearchKeyword(e.target.value)}
                                            placeholder="🔍 Tìm kiếm theo họ tên, @username hoặc số điện thoại..."
                                            className="w-full rounded-xl border border-slate-200 bg-white px-3.5 py-2 pr-8 text-xs font-medium text-slate-800 outline-none transition focus:border-purple-500 focus:ring-2 focus:ring-purple-200 placeholder:text-slate-400"
                                        />
                                        {userSearchKeyword && (
                                            <button
                                                type="button"
                                                onClick={() => setUserSearchKeyword('')}
                                                className="absolute right-2.5 top-2 text-slate-400 hover:text-slate-600 text-xs rounded-full w-4 h-4 flex items-center justify-center cursor-pointer"
                                            >
                                                ✕
                                            </button>
                                        )}
                                    </div>

                                    {/* Khung danh sách khách hàng cuộn mượt Checkbox */}
                                    {(() => {
                                        const kw = userSearchKeyword.trim().toLowerCase()
                                        const filteredUsers = usersList.filter((u) => {
                                            if (!kw) return true
                                            const name = (u.fullName || '').toLowerCase()
                                            const uname = (u.username || u.userName || '').toLowerCase()
                                            const phone = (u.phoneNumber || u.phone || '').toLowerCase()
                                            const email = (u.email || '').toLowerCase()
                                            return name.includes(kw) || uname.includes(kw) || phone.includes(kw) || email.includes(kw)
                                        })

                                        return (
                                            <div className="rounded-2xl border border-slate-200/80 bg-white p-2 max-h-56 overflow-y-auto custom-scrollbar space-y-1">
                                                {usersLoading ? (
                                                    <div className="py-8 text-center text-xs text-slate-400">
                                                        ⏳ Đang tải danh sách khách hàng...
                                                    </div>
                                                ) : filteredUsers.length === 0 ? (
                                                    <div className="py-8 text-center text-xs text-slate-400">
                                                        Không tìm thấy khách hàng nào phù hợp
                                                    </div>
                                                ) : (
                                                    filteredUsers.map((u) => {
                                                        const uid = u.userId || u.id
                                                        const isSelected = (values.userIds || []).includes(uid)
                                                        const uname = u.username || u.userName
                                                        const phone = u.phoneNumber || u.phone
                                                        const fullName = u.fullName || `User #${uid}`

                                                        const handleToggle = () => {
                                                            const current = values.userIds || []
                                                            if (isSelected) {
                                                                setFieldValue('userIds', current.filter((id) => id !== uid))
                                                            } else {
                                                                setFieldValue('userIds', [...current, uid])
                                                            }
                                                        }

                                                        return (
                                                            <div
                                                                key={uid}
                                                                onClick={handleToggle}
                                                                className={`flex items-center justify-between p-2 rounded-xl border transition-all cursor-pointer select-none ${
                                                                    isSelected
                                                                        ? 'bg-purple-50/80 border-purple-200 text-purple-900 shadow-2xs'
                                                                        : 'bg-white border-transparent hover:bg-slate-50 hover:border-slate-100 text-slate-700'
                                                                }`}
                                                            >
                                                                <div className="flex items-center gap-3 min-w-0 flex-1">
                                                                    {/* Custom Checkbox */}
                                                                    <div className={`w-4 h-4 rounded-md border flex items-center justify-center transition-colors shrink-0 ${
                                                                        isSelected
                                                                            ? 'bg-purple-600 border-purple-600 text-white'
                                                                            : 'border-slate-300 bg-white'
                                                                    }`}>
                                                                        {isSelected && (
                                                                            <svg className="w-3 h-3" fill="none" viewBox="0 0 24 24" stroke="currentColor" strokeWidth={3}>
                                                                                <path strokeLinecap="round" strokeLinejoin="round" d="M5 13l4 4L19 7" />
                                                                            </svg>
                                                                        )}
                                                                    </div>

                                                                    {/* Avatar */}
                                                                    <div className="w-8 h-8 rounded-full bg-gradient-to-tr from-purple-500 to-indigo-600 text-white font-bold text-xs flex items-center justify-center shrink-0 shadow-2xs">
                                                                        {fullName.charAt(0).toUpperCase()}
                                                                    </div>

                                                                    {/* Thông tin */}
                                                                    <div className="min-w-0 flex-1">
                                                                        <div className="flex items-center gap-1.5 flex-wrap">
                                                                            <span className="font-bold text-xs text-slate-800 truncate">
                                                                                {fullName}
                                                                            </span>
                                                                            {uname && (
                                                                                <span className="text-[11px] font-semibold text-purple-600">
                                                                                    @{uname}
                                                                                </span>
                                                                            )}
                                                                        </div>
                                                                        <div className="text-[11px] text-slate-400 truncate">
                                                                            {phone || u.email || 'Chưa cập nhật SĐT'}
                                                                        </div>
                                                                    </div>
                                                                </div>

                                                                {/* Badge Đã chọn */}
                                                                {isSelected && (
                                                                    <span className="text-[10px] font-bold text-purple-700 bg-purple-100/90 px-2 py-0.5 rounded-full shrink-0 border border-purple-200 ml-2">
                                                                        Đã chọn
                                                                    </span>
                                                                )}
                                                            </div>
                                                        )
                                                    })
                                                )}
                                            </div>
                                        )
                                    })()}

                                    {touched.userIds && errors.userIds && (
                                        <p className="mt-1 text-xs font-medium text-red-500">{errors.userIds}</p>
                                    )}
                                    <p className="mt-1.5 text-[11px] text-slate-400 flex items-center gap-1">
                                        <span>💡</span>
                                        <span>Hệ thống sẽ tự động gán mã vào ví của những người dùng được đánh dấu.</span>
                                    </p>
                                </div>
                            </div>
                        ) : (
                            /* Cấu hình cho Voucher Công Khai (PUBLIC) */
                            <div className="space-y-2">
                                <label className="flex items-center justify-between text-xs font-black uppercase tracking-wider text-slate-700">
                                    <div className="flex items-center gap-1.5">
                                        <ThunderboltOutlined className="text-sky-600" />
                                        <span>Tổng Số Lượt Dùng Toàn Hệ Thống</span>
                                    </div>
                                    <span className="text-[11px] font-semibold text-slate-400">
                                        (Toàn bộ khách hàng dùng chung)
                                    </span>
                                </label>

                                <div className="flex items-center gap-3">
                                    <Field
                                        name="usageLimit"
                                        type="number"
                                        min="1"
                                        className="w-32 rounded-xl border border-slate-200 bg-slate-50/60 px-3 py-2 text-center font-mono text-sm font-black text-slate-800 outline-none transition focus:border-sky-500 focus:bg-white focus:ring-2 focus:ring-sky-200"
                                    />

                                    {/* Quick Presets for total usage */}
                                    <div className="flex items-center gap-1.5 flex-wrap">
                                        {[50, 100, 200, 500, 1000].map((preset) => {
                                            const isActive = Number(values.usageLimit) === preset
                                            return (
                                                <button
                                                    key={preset}
                                                    type="button"
                                                    onClick={() => setFieldValue('usageLimit', preset)}
                                                    className={`rounded-xl px-2.5 py-1 text-xs font-bold transition-all cursor-pointer ${
                                                        isActive
                                                            ? 'bg-sky-600 text-white shadow-xs'
                                                            : 'bg-slate-100 text-slate-600 hover:bg-slate-200'
                                                    }`}
                                                >
                                                    {preset}
                                                </button>
                                            )
                                        })}
                                    </div>
                                </div>
                                {touched.usageLimit && errors.usageLimit && (
                                    <p className="mt-1 text-xs font-medium text-red-500">{errors.usageLimit}</p>
                                )}
                            </div>
                        )}
                        </div>

                        {/* Footer Buttons (Cố định ở đáy) */}
                        <div className="flex items-center justify-end gap-3 px-5 py-3.5 border-t border-slate-100 bg-slate-50/60">
                            <button
                                type="button"
                                onClick={onClose}
                                disabled={submitting}
                                className="rounded-2xl border border-slate-200 bg-white px-5 py-2.5 text-xs font-bold text-slate-600 hover:bg-slate-50 transition cursor-pointer"
                            >
                                Hủy Bỏ
                            </button>
                            <button
                                type="submit"
                                disabled={submitting}
                                className={`flex items-center gap-2 rounded-2xl px-6 py-2.5 text-xs font-black text-white shadow-lg transition-all cursor-pointer ${
                                    submitting
                                        ? 'bg-slate-300 cursor-not-allowed shadow-none'
                                        : 'bg-gradient-to-r from-sky-600 to-indigo-600 hover:from-sky-500 hover:to-indigo-500 shadow-sky-500/30 active:scale-95'
                                }`}
                            >
                                <TagOutlined />
                                <span>{submitting ? 'Đang lưu...' : editing ? 'Cập Nhật Voucher' : 'Tạo Voucher Mới'}</span>
                            </button>
                        </div>
                    </Form>
                    )
                }}
            </Formik>
        </Modal>
    )
}
