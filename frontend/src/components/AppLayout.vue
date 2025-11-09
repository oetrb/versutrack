<template>
  <div class="page-container" :style="{ backgroundImage: `url(${bg})` }">
    <div class="overlay"></div>
    <Topbar />
    <div class="content">
      <slot />
    </div>
  </div>
</template>

<script setup>
import Topbar from './Topbar.vue'
import bg from "../assets/versutrack_logo.png"
</script>

<style scoped>
.page-container {
  display: flex;
  flex-direction: column; 
  height: 100vh;
  background-color: #f8f9fa;

  background-image: url('@/assets/versutrack_logo.png');
  background-size: 70%;
  background-repeat: no-repeat;
  background-position: center;

  position: relative; 
}

.overlay {
  position: absolute;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background-color: rgba(0, 0, 0, 0.5);
  z-index: 1;
  pointer-events: none;
}

nav {
  position: relative;
  z-index: 3;
  width: 100%;
}

.content {
  position: relative;
  z-index: 2;
  flex: 1;
  overflow-y: auto;
  width: 100%;
  padding: 10px 15px;
}

.content::-webkit-scrollbar {
  width: 8px;
}
.content::-webkit-scrollbar-track {
  background: transparent;
}
.content::-webkit-scrollbar-thumb {
  background-color: rgba(255, 255, 255, 0.3);
  border-radius: 4px;
  transition: background-color 0.3s ease;
}
.content::-webkit-scrollbar-thumb:hover {
  background-color: rgba(255, 255, 255, 0.6);
}
.content {
  scrollbar-width: thin;
  scrollbar-color: rgba(255, 255, 255, 0.3) transparent;
}
</style>
