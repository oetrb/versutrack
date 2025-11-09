import { createRouter, createWebHistory } from "vue-router"
import AuthService from '../services/auth.service'

const routes = [
  { path: "/login", component: () => import("../components/LoginView.vue") },
  { path: "/", component: () => import("../components/LoginView.vue") },
  { name: "NewData", path: "/add", component: () => import("../components/NewDataSelectView.vue") },
  { path: "/facilities", component: () => import("../components/FacilityView.vue") },
  { path: "/lines", component: () => import("../components/LinesView.vue") },
  { path: "/species", component: () => import("../components/SpeciesView.vue") },
  { path: "/strains", component: () => import("../components/StrainsView.vue") },
  { path: "/litters", component: () => import("../components/LittersView.vue") },
  { path: "/approvals", component: () => import("../components/ApprovalsView.vue") },
  { path: "/dashboard", component: () => import("../components/DashboardView.vue") },
  { name: "ProjectView", path: "/projects", component: () => import("../components/ProjectView.vue") },
  { name: "CreateProjectView", path: "/createproject", component: () => import("../components/CreateProjectView.vue") },
  { name: "EditProjectView", path: "/editproject/:id", component: () => import("../components/EditProjectView.vue") },
  { path: "/cages", component: () => import("../components/CagesView.vue") },
  { path: "/rooms", component: () => import("../components/RoomsView.vue") },
  { name: "CreateRoomView", path: "/createroom", component: () => import("../components/CreateRoomView.vue") },
  { name: "EditRoomView", path: "/editroom/:roomId", component: () => import("../components/EditRoomView.vue") },
  { name: "RoomBookingView", path: "/roombooking", component: () => import("../components/RoomBookingView.vue") },
  { name: "RoomOverviewView", path: "/roomoverview", component: () => import("../components/RoomOverviewView.vue") },
  { name: "CreateRoomBookingView", path: "/createbooking/:roomId?", component: () => import("../components/CreateRoomBookingView.vue") },
  { name: "EditRoomBookingView", path: "/editbooking/:roomBookingId", component: () => import("../components/EditRoomBookingView.vue") },
  { path: "/biotracking", component: () => import("../components/BioTrackingView.vue") },
  { name: "AnimalView", path: "/animals", component: () => import("../components/AnimalView.vue") },
  { name: "CreateAnimalView", path: "/createanimal", component: () => import("../components/CreateAnimalView.vue") },
  { name: "AnimalDetailView", path: "/animaldetails", component: () => import("../components/AnimalDetailView.vue") },
  { name: "EditAnimalView", path: "/editanimal/:id", component: () => import("../components/EditAnimalView.vue") },
  { path: "/documents", component: () => import("../components/DocumentsView.vue") },
  { path: "/tasks", component: () => import("../components/TasksView.vue") },
  { name: "CreateTaskView", path: "/createtask", component: () => import("../components/CreateTaskView.vue") },
  { name: "EditTaskView", path: "/edittask/:id", component: () => import("../components/EditTaskView.vue") },
  { name: "TaskArchiveView", path: "/taskarchive", component: () => import("../components/TaskArchiveView.vue") },
  { path: "/laboratory", component: () => import("../components/LabView.vue") },
  { path: "/probes", component: () => import("../components/ProbesView.vue") },
  { path: "/sectionshistology", component: () => import("../components/SectionsHistologyView.vue") },
  { path: "/createsectionshistology", component: () => import("../components/CreateSectionsHistologyView.vue") },
  { path: "/healthscreening", component: () => import("../components/HealthscreeningView.vue") },
  { path: "/treatments", component: () => import("../components/TreatmentView.vue") },
  { path: "/treatmentextern", component: () => import("../components/TreatmentExternView.vue") },
  { path: "/createtreatmentextern", name: "CreateTreatmentExternView", component: () => import("../components/CreateTreatmentExternView.vue") },
  { path: "/treatmentintern", component: () => import("../components/TreatmentInternView.vue") },
  { path: "/createtreatmentıntern", name: "CreateTreatmentInternView", component: () => import("../components/CreateTreatmentInternView.vue") },
  { path: "/breeding", component: () => import("../components/BreedingView.vue") },
  { path: "/settings", component: () => import("../components/SettingsView.vue") },
  { path: "/language", name: "LanguageSettingsView", component: () => import("../components/LanguageSettingsView.vue") },
  { path: '/sso/callback', name: 'SSOCallback', component: () => import('../components/SSOCallbackView.vue')}
]

const router = createRouter({
  history: createWebHistory("/versufront/"),
  routes
})

router.beforeEach((to, from, next) => {
  if (!AuthService.isAuthenticated() && to.path !== "/login") {
    next("/login")
  } else if (AuthService.isAuthenticated() && to.path === "/login") {
    next("/dashboard")
  } else {
    next()
  }
})

export default router