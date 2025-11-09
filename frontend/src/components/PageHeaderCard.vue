<template>
  <div class="page-header-card">
    <div class="icon-area">
      <slot name="icon">
        📁
      </slot>
    </div>
    <div class="title-area">
      <h2 class="page-title">{{ title }}</h2>
      <p v-if="subtitle" class="page-subtitle">{{ subtitle }}</p>
    </div>
    <div class="path-area">
      <span
        v-for="(crumb, index) in breadcrumbs"
        :key="index"
        class="breadcrumb"
      >
        <RouterLink
          v-if="crumb.to"
          :to="crumb.to"
          class="breadcrumb-link"
        >{{ crumb.label }}</RouterLink>
        <span v-else>{{ crumb.label }}</span>
        <span v-if="index < breadcrumbs.length - 1" class="breadcrumb-separator">›</span>
      </span>
    </div>
  </div>
</template>

<script setup>
import { RouterLink } from "vue-router"

defineProps({
  title: { type: String, required: true },
  subtitle: { type: String, default: "" },
  breadcrumbs: {
    type: Array,
    default: () => []
  }
})
</script>

<style scoped>
.page-header-card {
  display: flex;
  align-items: center;
  justify-content: space-between;
  background: #f9fbfd;
  border: 1px solid #d8e2eb;
  border-radius: 10px;
  padding: 12px 20px;
  margin-bottom: 16px;
  box-shadow: 0 2px 6px rgba(0, 66, 100, 0.05);
}

.icon-area {
  font-size: 22px;
  color: #004264;
  margin-right: 10px;
}

.title-area {
  flex: 1;
}

.page-title {
  font-size: 18px;
  font-weight: 700;
  color: #004264;
  margin: 0;
}

.page-subtitle {
  font-size: 13px;
  color: #456;
  margin: 2px 0 0 0;
}

.path-area {
  font-size: 13px;
  color: #004264;
  display: flex;
  align-items: center;
  gap: 4px;
}

.breadcrumb-link {
  color: #004264;
  text-decoration: none;
  font-weight: 600;
}
.breadcrumb-link:hover {
  text-decoration: underline;
}

.breadcrumb-separator {
  margin: 0 4px;
  color: #999;
}
</style>
