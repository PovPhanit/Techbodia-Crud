import { defineStore } from 'pinia';
import api from '@api/api';

export const useNotesStore = defineStore('notes', {
  state: () => ({
    notes: [] as any[],
    total: 0,
    loading: false,
    page: 0,
    pageSize: 6,
    search: '',
    sortBy: 'title',
    desc: true
  }),
  actions: {
    async fetch() {
      this.loading = true;
      try {
        const res = await api.get('/notes', {
          params: {
            search: this.search || undefined,
            sortBy: this.sortBy,
            desc: this.desc,
            limit: this.pageSize,
            offset: this.page * this.pageSize
          }
        });
        this.notes = res.data.data;
        this.total = res.data.total ?? 0;
      } finally {
        this.loading = false;
      }
    },
    async create(payload: { title: string; content?: string }) {
      await api.post('/notes', payload);
      await this.fetch();
    },
    async update(id: string, payload: { title: string; content?: string }) {
      await api.put(`/notes/${id}`, payload);
      await this.fetch();
    },
    async remove(id: string) {
      await api.delete(`/notes/${id}`);
      await this.fetch();
    },
    setSearch(q: string) {
      this.search = q;
      this.page = 0;
    },
    setSort(by: string) {
      this.sortBy = by;
    },
    toggleDesc() {
      this.desc = !this.desc;
    },
    nextPage() {
      if ((this.page + 1) * this.pageSize < this.total) {
        this.page++;
        this.fetch();
      }
    },
    prevPage() {
      if (this.page > 0) {
        this.page--;
        this.fetch();
      }
    }
  }
});
