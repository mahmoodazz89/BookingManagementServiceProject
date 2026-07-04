import { Container, Typography, Paper, Box, Divider } from "@mui/material";
import BookingForm from "../components/BookingForm";
import BookingList from "../components/BookingList";

export default function Home() {
  return (
    <Container maxWidth="lg" sx={{ mt: 5 }}>
      <Paper elevation={3} sx={{ p: 4 }}>
        <Typography variant="h4" fontWeight="bold" gutterBottom>
          Booking Management
        </Typography>

        <Typography color="text.secondary">
          Create bookings, view existing bookings and cancel them.
        </Typography>

        <Box mt={5}>
          <BookingForm />
        </Box>

        <Divider sx={{ my: 5 }} />

        <Box>
          <BookingList />
        </Box>
      </Paper>
    </Container>
  );
}
