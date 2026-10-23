import { createSlice } from '@reduxjs/toolkit'
import {
    createAdminVoucher,
    getAdminVouchers,
    toggleAdminVoucher,
    updateAdminVoucher,
    deleteAdminVoucher,
} from '../../actions/admin/adminVoucherAction'
import { normalizePagedResult } from '../../../utils/helpers/api'

const initialState = {
    items: [],
    total: 0,
    totalPages: 0,
    page: 1,
    pageSize: 10,
    loading: false,
    submitting: false,
    error: null,
}

const adminVoucherSlice = createSlice({
    name: 'adminVoucher',
    initialState,
    reducers: {},
    extraReducers: (builder) => {
        builder
            .addCase(getAdminVouchers.pending, (state) => {
                state.loading = true
                state.error = null
            })
            .addCase(getAdminVouchers.fulfilled, (state, action) => {
                state.loading = false
                const normalized = normalizePagedResult(action.payload, state.pageSize || 10)
                state.items = normalized.items
                state.total = normalized.total
                state.totalPages = normalized.totalPages
                state.page = normalized.page
                state.pageSize = normalized.pageSize
            })
            .addCase(getAdminVouchers.rejected, (state, action) => {
                state.loading = false
                state.error = action.payload
            })
            .addCase(createAdminVoucher.pending, (state) => {
                state.submitting = true
                state.error = null
            })
            .addCase(createAdminVoucher.fulfilled, (state, action) => {
                state.submitting = false
                if (action.payload?.voucherId) {
                    if (state.items.length < state.pageSize) {
                        state.items.unshift(action.payload)
                    }
                    state.total += 1
                }
            })
            .addCase(createAdminVoucher.rejected, (state, action) => {
                state.submitting = false
                state.error = action.payload
            })
            .addCase(updateAdminVoucher.pending, (state) => {
                state.submitting = true
                state.error = null
            })
            .addCase(updateAdminVoucher.fulfilled, (state, action) => {
                state.submitting = false
                const updated = action.payload
                if (updated?.voucherId) {
                    const idx = state.items.findIndex((x) => x.voucherId === updated.voucherId)
                    if (idx !== -1) state.items[idx] = updated
                }
            })
            .addCase(updateAdminVoucher.rejected, (state, action) => {
                state.submitting = false
                state.error = action.payload
            })
            .addCase(toggleAdminVoucher.fulfilled, (state, action) => {
                const { id } = action.payload
                const idx = state.items.findIndex((x) => x.voucherId === id)
                if (idx !== -1) {
                    state.items[idx] = { ...state.items[idx], isActive: !state.items[idx].isActive }
                }
            })
            .addCase(deleteAdminVoucher.fulfilled, (state, action) => {
                const id = action.payload
                state.items = state.items.filter((x) => (x.voucherId ?? x.id) !== id)
                state.total = Math.max(0, state.total - 1)
            })
    },
})

export default adminVoucherSlice.reducer
