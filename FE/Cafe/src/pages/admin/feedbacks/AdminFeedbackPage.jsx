import { useCallback, useEffect, useState } from 'react'
import { useDispatch, useSelector } from 'react-redux'
import { 
    Rate, 
    Switch, 
    Button, 
    Modal, 
    Input, 
    Form, 
    Image, 
    Select,
    Space,
    Avatar,
    Popconfirm,
    Tooltip
} from 'antd'
import { 
    MessageOutlined, 
    UserOutlined, 
    DeleteOutlined, 
    EditOutlined,
    RollbackOutlined,
    CheckCircleFilled,
    PictureOutlined
} from '@ant-design/icons'
import dayjs from 'dayjs'
import { 
    fetchAllFeedbacks, 
    toggleFeedbackVisibility, 
    replyToFeedback,
    deleteReply,
    deleteFeedback
} from '../../../redux/actions/admin/adminFeedbackAction'
import { adminProductService } from '../../../services/admin/AdminProductService'
import { unwrapApi } from '../../../utils/helpers/api'
import { AppToast } from '../../../components/common/AppNotification'
import AdminTable from '../../../components/admin/common/AdminTable'

/**
 * AdminFeedbackPage Component
 * Trang quản lý đánh giá (Feedback) của khách hàng dành cho Admin.
 * Hỗ trợ phân trang, bộ lọc đa dạng, xem ảnh, ẩn/hiện, gửi/sửa/xóa phản hồi và xóa vĩnh viễn đánh giá.
 */
export default function AdminFeedbackPage() {
    const dispatch = useDispatch()
    const { feedbacks, total, page, pageSize, loading, actionLoading } = useSelector(s => s.admin.feedback)

    // Filters matching Backend Specification
    const [filterProductId, setFilterProductId] = useState(null)
    const [filterRating, setFilterRating] = useState(null)
    const [filterHasImages, setFilterHasImages] = useState(null)
    const [filterIsVisible, setFilterIsVisible] = useState(null)
    const [filterIsReplied, setFilterIsReplied] = useState(null)
    const [filterSortBy, setFilterSortBy] = useState('newest')
    
    // Product options for filter
    const [productList, setProductList] = useState([])
    const [loadingProducts, setLoadingProducts] = useState(false)

    const [isReplyModalVisible, setIsReplyModalVisible] = useState(false)
    const [currentFeedback, setCurrentFeedback] = useState(null)
    const [form] = Form.useForm()

    useEffect(() => {
        let isMounted = true
        const fetchProducts = async () => {
            try {
                setLoadingProducts(true)
                const res = await adminProductService.getProducts({ pageNumber: 1, pageSize: 100 })
                const data = unwrapApi(res)
                const items = data?.items || (Array.isArray(data) ? data : [])
                if (isMounted) {
                    setProductList(items)
                }
            } catch {
                // Non-blocking: fail gracefully
            } finally {
                if (isMounted) setLoadingProducts(false)
            }
        }
        fetchProducts()
        return () => {
            isMounted = false
        }
    }, [])

    const loadData = useCallback((p = 1, pSize = 10) => {
        dispatch(fetchAllFeedbacks({
            pageNumber: p,
            pageSize: pSize,
            productId: filterProductId || undefined,
            rating: filterRating,
            hasImages: filterHasImages,
            isVisible: filterIsVisible,
            isReplied: filterIsReplied,
            sortBy: filterSortBy
        }))
    }, [dispatch, filterProductId, filterRating, filterHasImages, filterIsVisible, filterIsReplied, filterSortBy])

    useEffect(() => {
        loadData(1, pageSize || 10)
    }, [loadData, pageSize])

    const handlePageChange = (newPage) => {
        loadData(newPage, pageSize || 10)
    }

    const handleToggleVisibility = async (id, currentVisible) => {
        const res = await dispatch(toggleFeedbackVisibility(id))
        if (toggleFeedbackVisibility.fulfilled.match(res)) {
            AppToast.success(currentVisible ? 'Đã ẩn đánh giá khỏi trang người dùng' : 'Đã hiện công khai đánh giá')
        }
    }

    const handleOpenReplyModal = (record) => {
        setCurrentFeedback(record)
        form.setFieldsValue({
            replyContent: record.adminReply?.replyContent || ''
        })
        setIsReplyModalVisible(true)
    }

    const handleReplySubmit = async (values) => {
        if (!currentFeedback) return
        
        const res = await dispatch(replyToFeedback({ 
            id: currentFeedback.feedbackId, 
            replyContent: values.replyContent.trim() 
        }))

        if (replyToFeedback.fulfilled.match(res)) {
            AppToast.success('Phản hồi đánh giá thành công!')
            setIsReplyModalVisible(false)
            form.resetFields()
            loadData(page, pageSize)
        }
    }

    const handleDeleteReply = async (id) => {
        const res = await dispatch(deleteReply(id))
        if (deleteReply.fulfilled.match(res)) {
            AppToast.success('Xóa phản hồi của quán thành công!')
            if (isReplyModalVisible && currentFeedback?.feedbackId === id) {
                setIsReplyModalVisible(false)
            }
            loadData(page, pageSize)
        }
    }

    const handleDeleteFeedback = async (id) => {
        const res = await dispatch(deleteFeedback(id))
        if (deleteFeedback.fulfilled.match(res)) {
            AppToast.success('Xóa vĩnh viễn đánh giá thành công!')
            loadData(page, pageSize)
        }
    }

    const hasActiveFilters = filterProductId !== null || filterRating !== null || filterHasImages !== null || filterIsVisible !== null || filterIsReplied !== null || filterSortBy !== 'newest'

    const handleResetFilters = () => {
        setFilterProductId(null)
        setFilterRating(null)
        setFilterHasImages(null)
        setFilterIsVisible(null)
        setFilterIsReplied(null)
        setFilterSortBy('newest')
    }

    const columns = [
        {
            title: 'Mã / Đơn',
            key: 'feedbackId',
            width: 100,
            render: (_, record) => (
                <div className="flex flex-col gap-1">
                    <span className="font-black text-slate-800 text-xs">#{record.feedbackId}</span>
                    {record.orderId ? (
                        <span className="text-[11px] font-semibold text-sky-700 bg-sky-50 px-1.5 py-0.5 rounded border border-sky-100 whitespace-nowrap inline-block w-fit">
                            Đơn #{record.orderId}
                        </span>
                    ) : null}
                </div>
            )
        },
        {
            title: 'Sản phẩm',
            key: 'product',
            width: 230,
            render: (_, record) => (
                <div className="flex items-center gap-3">
                    <div className="h-12 w-12 shrink-0 rounded-xl overflow-hidden bg-slate-100 border border-slate-200/80 shadow-2xs flex items-center justify-center">
                        {record.productImage ? (
                            <img src={record.productImage} alt={record.productName} className="h-full w-full object-cover" />
                        ) : (
                            <span className="text-slate-400 text-base">☕</span>
                        )}
                    </div>
                    <div className="min-w-0">
                        <p className="font-bold text-slate-800 text-sm truncate" title={record.productName}>
                            {record.productName || 'Sản phẩm'}
                        </p>
                        <div className="flex items-center gap-1.5 mt-1">
                            {record.sizeName && (
                                <span className="text-[11px] font-bold text-amber-800 bg-amber-50 px-1.5 py-0.2 rounded border border-amber-200/60">
                                    Size {record.sizeName}
                                </span>
                            )}
                            {record.productId && (
                                <button
                                    type="button"
                                    onClick={() => setFilterProductId(record.productId)}
                                    className="text-[10px] text-slate-400 hover:text-sky-600 font-medium hover:underline cursor-pointer transition-colors"
                                    title="Bấm để lọc theo món này"
                                >
                                    SP #{record.productId}
                                </button>
                            )}
                        </div>
                    </div>
                </div>
            )
        },
        {
            title: 'Khách hàng',
            key: 'customer',
            width: 180,
            render: (_, record) => (
                <div className="flex items-center gap-2.5">
                    <Avatar 
                        src={record.userAvatar} 
                        icon={<UserOutlined />} 
                        className="shrink-0 bg-slate-100 text-slate-400 border border-slate-200 shadow-2xs font-bold"
                        size={38}
                    >
                        {(record.userName || 'K').charAt(0).toUpperCase()}
                    </Avatar>
                    <div className="min-w-0">
                        <p className="font-semibold text-slate-800 text-xs truncate" title={record.userName}>
                            {record.userName || 'Khách hàng'}
                        </p>
                        {record.userId && (
                            <p className="text-[10px] font-medium text-slate-400">UID: #{record.userId}</p>
                        )}
                    </div>
                </div>
            )
        },
        {
            title: 'Nội dung đánh giá & Phản hồi',
            dataIndex: 'comment',
            key: 'comment',
            width: 320,
            render: (text, record) => (
                <div className="space-y-2">
                    <div className="flex items-center gap-2">
                        <Rate disabled defaultValue={record.rating} className="text-xs text-amber-400" />
                        <span className="text-xs font-bold text-slate-600">({record.rating}/5)</span>
                    </div>
                    
                    <p className="text-sm text-slate-700 leading-relaxed mb-0">
                        {text || <span className="text-slate-400 italic text-xs">(Không có nhận xét bằng chữ)</span>}
                    </p>

                    {/* Customer Images */}
                    {record.images && record.images.length > 0 && (
                        <div className="flex items-center gap-1.5 flex-wrap pt-1">
                            <span className="text-[11px] text-slate-400 flex items-center gap-1 mr-1">
                                <PictureOutlined /> Ảnh ({record.images.length}):
                            </span>
                            <Image.PreviewGroup>
                                {record.images.map((img, i) => (
                                    <Image 
                                        key={i} 
                                        src={img} 
                                        width={42} 
                                        height={42} 
                                        className="object-cover rounded-lg border border-slate-200 shadow-2xs hover:scale-105 transition-transform" 
                                    />
                                ))}
                            </Image.PreviewGroup>
                        </div>
                    )}

                    {/* Admin Reply Quote Box */}
                    {record.adminReply?.replyContent && (
                        <div className="p-2.5 rounded-xl bg-sky-50/80 border border-sky-100 text-xs space-y-1">
                            <div className="flex items-center justify-between gap-2 text-sky-800 font-bold text-[11px]">
                                <div className="flex items-center gap-1">
                                    <CheckCircleFilled className="text-sky-600 text-xs" />
                                    <span>Quán phản hồi ({record.adminReply.adminName || 'Admin'}):</span>
                                </div>
                                {record.adminReply.createdAt && (
                                    <span className="text-[10px] text-slate-400 font-normal">
                                        {dayjs(record.adminReply.createdAt).format('DD/MM HH:mm')}
                                    </span>
                                )}
                            </div>
                            <p className="text-slate-700 text-xs mb-0 pl-3 border-l-2 border-sky-300">
                                {record.adminReply.replyContent}
                            </p>
                        </div>
                    )}
                </div>
            )
        },
        {
            title: 'Thời gian',
            key: 'createdAt',
            width: 130,
            render: (_, record) => (
                <div className="text-xs text-slate-600">
                    <p className="font-medium text-slate-700">{dayjs(record.createdAt).format('DD/MM/YYYY')}</p>
                    <p className="text-slate-400 text-[11px]">{dayjs(record.createdAt).format('HH:mm:ss')}</p>
                    {record.updatedAt && (
                        <span className="text-[10px] text-amber-600 italic block mt-0.5">
                            (Đã sửa: {dayjs(record.updatedAt).format('DD/MM HH:mm')})
                        </span>
                    )}
                </div>
            )
        },
        {
            title: 'Hiển thị',
            key: 'isVisible',
            width: 90,
            align: 'center',
            render: (_, record) => (
                <Switch 
                    checked={record.isVisible} 
                    onChange={() => handleToggleVisibility(record.feedbackId, record.isVisible)}
                    loading={actionLoading}
                    checkedChildren="Hiện"
                    unCheckedChildren="Ẩn"
                />
            )
        },
        {
            title: 'Hành động',
            key: 'action',
            width: 175,
            align: 'center',
            render: (_, record) => {
                const hasReply = Boolean(record.isReplied || record.adminReply?.replyContent)

                return (
                    <div className="flex flex-col items-center gap-2.5 py-1">
                        {/* 1. Badge Trạng thái phản hồi */}
                        {hasReply ? (
                            <span className="inline-flex items-center gap-1.5 px-2.5 py-0.5 rounded-full text-[11px] font-bold bg-emerald-50 text-emerald-700 border border-emerald-200 shadow-2xs">
                                <CheckCircleFilled className="text-emerald-500 text-[10px]" />
                                <span>Đã phản hồi</span>
                            </span>
                        ) : (
                            <span className="inline-flex items-center gap-1.5 px-2.5 py-0.5 rounded-full text-[11px] font-bold bg-amber-50 text-amber-700 border border-amber-200 shadow-2xs">
                                <span className="h-1.5 w-1.5 rounded-full bg-amber-500 animate-pulse" />
                                <span>Chưa phản hồi</span>
                            </span>
                        )}
                        
                        {/* 2. Cụm nút bấm thao tác */}
                        <div className="flex items-center justify-center gap-1.5 flex-wrap">
                            {hasReply ? (
                                <>
                                    {/* Sửa phản hồi */}
                                    <Tooltip title="Chỉnh sửa nội dung phản hồi của quán">
                                        <button
                                            type="button"
                                            className="admin-action-btn admin-action-btn-edit cursor-pointer !px-2.5"
                                            onClick={() => handleOpenReplyModal(record)}
                                        >
                                            <EditOutlined />
                                            <span>Sửa</span>
                                        </button>
                                    </Tooltip>

                                    {/* Thu hồi / Xóa phản hồi quán */}
                                    <Popconfirm
                                        title="Xóa phản hồi của quán?"
                                        description="Khách hàng sẽ không còn thấy nội dung trả lời này nữa."
                                        okText="Xóa lời đáp"
                                        cancelText="Hủy"
                                        okButtonProps={{ danger: true }}
                                        onConfirm={() => handleDeleteReply(record.feedbackId)}
                                    >
                                        <Tooltip title="Thu hồi phản hồi của quán">
                                            <button
                                                type="button"
                                                className="admin-action-btn bg-amber-50 text-amber-700 border-amber-200 hover:bg-amber-100 hover:border-amber-300 cursor-pointer !px-2.5"
                                            >
                                                <RollbackOutlined />
                                            </button>
                                        </Tooltip>
                                    </Popconfirm>
                                </>
                            ) : (
                                /* Gửi phản hồi mới */
                                <Tooltip title="Gửi phản hồi chăm sóc khách hàng">
                                    <button
                                        type="button"
                                        className="admin-action-btn bg-sky-50 text-sky-700 border-sky-200 hover:bg-sky-600 hover:text-white hover:border-sky-600 transition-all cursor-pointer"
                                        onClick={() => handleOpenReplyModal(record)}
                                    >
                                        <MessageOutlined />
                                        <span>Phản hồi</span>
                                    </button>
                                </Tooltip>
                            )}

                            {/* Xóa vĩnh viễn đánh giá */}
                            <Popconfirm
                                title="Xóa vĩnh viễn đánh giá này?"
                                description="Toàn bộ hình ảnh và phản hồi đi kèm sẽ bị xóa sạch khỏi hệ thống!"
                                okText="Xác nhận xóa"
                                cancelText="Hủy"
                                okButtonProps={{ danger: true }}
                                onConfirm={() => handleDeleteFeedback(record.feedbackId)}
                            >
                                <Tooltip title="Xóa vĩnh viễn đánh giá">
                                    <button
                                        type="button"
                                        className="admin-action-btn admin-action-btn-delete cursor-pointer !px-2.5"
                                    >
                                        <DeleteOutlined />
                                    </button>
                                </Tooltip>
                            </Popconfirm>
                        </div>
                    </div>
                )
            }
        }
    ]

    return (
        <div className="space-y-4">
            <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3">
                <div>
                    <h2 className="text-2xl font-bold text-slate-800 flex items-center gap-2.5">
                        <span>Quản lý Đánh giá Khách hàng</span>
                        {total > 0 && (
                            <span className="text-xs font-semibold px-2.5 py-1 rounded-full bg-slate-100 text-slate-600">
                                {total} đánh giá
                            </span>
                        )}
                    </h2>
                    <p className="text-xs text-slate-500 mt-1">
                        Kiểm duyệt đánh giá, xem ảnh thực tế từ khách hàng và gửi phản hồi chăm sóc khách hàng
                    </p>
                </div>
            </div>
            
            {/* Filter Toolbar Matching Backend Specification */}
            <div className="flex flex-wrap items-center justify-between gap-3 bg-white/80 backdrop-blur-xl p-4 rounded-[24px] border border-black/[0.06] shadow-apple">
                <div className="flex flex-wrap items-center gap-2.5">
                    {/* 0. Product Filter */}
                    <Select 
                        placeholder="Lọc theo món"
                        allowClear
                        showSearch
                        optionFilterProp="label"
                        loading={loadingProducts}
                        value={filterProductId || undefined}
                        className="apple-select min-w-[200px]"
                        popupClassName="apple-select-dropdown"
                        onChange={(val) => setFilterProductId(val ?? null)}
                        options={productList.map(p => ({
                            value: p.productId,
                            label: `${p.name} (SP #${p.productId})`
                        }))}
                    />

                    {/* 1. Rating Filter */}
                    <Select 
                        placeholder="Lọc số sao"
                        allowClear
                        value={filterRating || undefined}
                        className="apple-select min-w-[130px]"
                        popupClassName="apple-select-dropdown"
                        onChange={(val) => setFilterRating(val ?? null)}
                        options={[
                            { value: 5, label: '5 sao' },
                            { value: 4, label: '4 sao' },
                            { value: 3, label: '3 sao' },
                            { value: 2, label: '2 sao' },
                            { value: 1, label: '1 sao' },
                        ]}
                    />

                    {/* 2. Has Images Filter */}
                    <Select 
                        placeholder="Hình ảnh"
                        allowClear
                        value={filterHasImages !== null ? filterHasImages : undefined}
                        className="apple-select min-w-[145px]"
                        popupClassName="apple-select-dropdown"
                        onChange={(val) => setFilterHasImages(val ?? null)}
                        options={[
                            { value: true, label: 'Có ảnh đính kèm' },
                            { value: false, label: 'Không có ảnh' },
                        ]}
                    />

                    {/* 3. Visibility Filter */}
                    <Select 
                        placeholder="Hiển thị"
                        allowClear
                        value={filterIsVisible !== null ? filterIsVisible : undefined}
                        className="apple-select min-w-[145px]"
                        popupClassName="apple-select-dropdown"
                        onChange={(val) => setFilterIsVisible(val ?? null)}
                        options={[
                            { value: true, label: 'Đang hiển thị' },
                            { value: false, label: 'Đang bị ẩn' },
                        ]}
                    />

                    {/* 4. IsReplied Filter */}
                    <Select 
                        placeholder="Phản hồi"
                        allowClear
                        value={filterIsReplied !== null ? filterIsReplied : undefined}
                        className="apple-select min-w-[150px]"
                        popupClassName="apple-select-dropdown"
                        onChange={(val) => setFilterIsReplied(val ?? null)}
                        options={[
                            { value: true, label: 'Đã phản hồi' },
                            { value: false, label: 'Chưa phản hồi' },
                        ]}
                    />

                    {/* 5. SortBy Filter */}
                    <Select 
                        placeholder="Sắp xếp theo"
                        value={filterSortBy}
                        className="apple-select min-w-[165px]"
                        popupClassName="apple-select-dropdown"
                        onChange={(val) => setFilterSortBy(val || 'newest')}
                        options={[
                            { value: 'newest', label: 'Mới nhất' },
                            { value: 'oldest', label: 'Cũ nhất' },
                            { value: 'highest', label: 'Đánh giá cao nhất' },
                            { value: 'lowest', label: 'Đánh giá thấp nhất' },
                        ]}
                    />
                </div>

                {hasActiveFilters && (
                    <button
                        type="button"
                        onClick={handleResetFilters}
                        className="h-[38px] px-3.5 rounded-[16px] text-xs font-semibold text-[#86868B] hover:text-[#1D1D1F] hover:bg-black/[0.05] transition-all cursor-pointer"
                    >
                        Đặt lại bộ lọc
                    </button>
                )}
            </div>

            <AdminTable 
                columns={columns}
                dataSource={feedbacks}
                rowKey="feedbackId"
                loading={loading}
                currentPage={page}
                pageSize={pageSize}
                totalItems={total}
                onPageChange={handlePageChange}
                scroll={{ x: 1100 }}
            />

            {/* Reply Modal */}
            <Modal
                title={
                    <div className="flex items-center gap-2">
                        <MessageOutlined className="text-sky-600" />
                        <span>{currentFeedback?.adminReply ? 'Chỉnh sửa phản hồi quán' : 'Gửi phản hồi khách hàng'}</span>
                    </div>
                }
                open={isReplyModalVisible}
                onCancel={() => setIsReplyModalVisible(false)}
                footer={null}
                destroyOnClose
            >
                {currentFeedback && (
                    <div className="mb-4 p-3.5 bg-slate-50 border border-slate-100 rounded-xl space-y-2.5">
                        <div className="flex items-center gap-3">
                            <div className="h-10 w-10 shrink-0 rounded-lg overflow-hidden bg-white border border-slate-200 flex items-center justify-center">
                                {currentFeedback.productImage ? (
                                    <img src={currentFeedback.productImage} alt={currentFeedback.productName} className="h-full w-full object-cover" />
                                ) : (
                                    <span className="text-slate-400 text-sm">☕</span>
                                )}
                            </div>
                            <div className="min-w-0 flex-1">
                                <div className="flex items-center justify-between gap-2">
                                    <p className="font-bold text-slate-800 text-xs truncate">
                                        {currentFeedback.productName} {currentFeedback.sizeName ? `(Size ${currentFeedback.sizeName})` : ''}
                                    </p>
                                    {currentFeedback.orderId && (
                                        <span className="text-[10px] text-sky-700 font-semibold bg-sky-50 px-1.5 py-0.2 rounded border border-sky-100 shrink-0">
                                            Đơn #{currentFeedback.orderId}
                                        </span>
                                    )}
                                </div>
                                <div className="flex items-center gap-2 mt-0.5">
                                    <span className="text-xs text-slate-600 font-medium">{currentFeedback.userName}</span>
                                    <Rate disabled defaultValue={currentFeedback.rating} className="text-[10px] text-amber-400" />
                                </div>
                            </div>
                        </div>
                        <div className="pt-2 border-t border-slate-200/60">
                            <p className="text-slate-700 text-xs mb-0">
                                {currentFeedback.comment || <span className="text-slate-400 italic">(Khách hàng không để lại nhận xét bằng chữ)</span>}
                            </p>
                        </div>
                    </div>
                )}
                
                <Form form={form} layout="vertical" onFinish={handleReplySubmit}>
                    <Form.Item 
                        name="replyContent" 
                        label="Nội dung phản hồi của Quán"
                        rules={[
                            { required: true, message: 'Vui lòng nhập nội dung phản hồi!' },
                            { max: 1000, message: 'Nội dung phản hồi tối đa 1000 ký tự!' }
                        ]}
                    >
                        <Input.TextArea 
                            rows={4} 
                            placeholder="Cảm ơn bạn đã ủng hộ quán! Rất mong được phục vụ bạn lần sau..." 
                            maxLength={1000}
                            showCount
                        />
                    </Form.Item>
                    
                    <div className="flex items-center justify-between pt-2">
                        <div>
                            {currentFeedback?.isReplied && (
                                <Popconfirm
                                    title="Xóa phản hồi này?"
                                    description="Nội dung phản hồi của quán sẽ bị gỡ bỏ."
                                    okText="Xóa"
                                    cancelText="Hủy"
                                    okButtonProps={{ danger: true }}
                                    onConfirm={() => handleDeleteReply(currentFeedback.feedbackId)}
                                >
                                    <Button danger type="text" className="!text-xs">
                                        Xóa phản hồi này
                                    </Button>
                                </Popconfirm>
                            )}
                        </div>

                        <Space>
                            <Button onClick={() => setIsReplyModalVisible(false)}>Hủy</Button>
                            <Button type="primary" htmlType="submit" loading={actionLoading}>
                                {currentFeedback?.isReplied ? 'Lưu thay đổi' : 'Gửi phản hồi'}
                            </Button>
                        </Space>
                    </div>
                </Form>
            </Modal>
        </div>
    )
}
