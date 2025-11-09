<template>
  <div id="app">
    <router-view/>
  </div>
</template>

<script>
import LoginView from './components/LoginView.vue';

export default {
  name: 'App',
  components: {
    LoginView
  }
}
</script>

<style>

</style>