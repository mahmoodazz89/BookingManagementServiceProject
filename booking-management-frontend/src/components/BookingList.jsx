import { useState } from "react";
import {
  Box,
  Button,
  TextField,
  Typography,
  Alert,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Paper,
} from "@mui/material";

import { getBookingsByResource, cancelBooking } from "../api/bookingApi";

export default function BookingList() {
  const [resourceId, setResourceId] = useState("");
  const [bookings, setBookings] = useState([]);
  const [message, setMessage] = useState("");
  const [messageType, setMessageType] = useState("success");

  const loadBookings = async () => {
    try {
      const data = await getBookingsByResource(resourceId);
      setBookings(data);
      setMessage("");
    } catch (error) {
      setBookings([]);
      setMessageType("error");
      setMessage(error.response?.data?.message || "Failed to load bookings.");
    }
  };

  const handleCancel = async (id) => {
    try {
      await cancelBooking(id);
      setMessageType("success");
      setMessage("Booking cancelled successfully.");
      await loadBookings();
    } catch (error) {
      setMessageType("error");
      setMessage(error.response?.data?.message || "Failed to cancel booking.");
    }
  };

  return (
    <Box>
      <Typography variant="h6" fontWeight="bold" mb={2}>
        Bookings By Resource
      </Typography>

      {message && (
        <Alert severity={messageType} sx={{ mb: 2 }}>
          {message}
        </Alert>
      )}

      <Box display="flex" gap={2} mb={3}>
        <TextField
          fullWidth
          label="Resource ID"
          value={resourceId}
          onChange={(e) => setResourceId(e.target.value)}
        />

        <Button variant="contained" onClick={loadBookings}>
          Search
        </Button>
      </Box>

      <TableContainer component={Paper} variant="outlined">
        <Table>
          <TableHead>
            <TableRow>
              <TableCell>User</TableCell>
              <TableCell>Start</TableCell>
              <TableCell>End</TableCell>
              <TableCell>Status</TableCell>
              <TableCell align="right">Action</TableCell>
            </TableRow>
          </TableHead>

          <TableBody>
            {bookings.map((booking) => (
              <TableRow key={booking.id}>
                <TableCell>{booking.userId}</TableCell>
                <TableCell>
                  {new Date(booking.startDateTime + "Z").toLocaleString()}
                </TableCell>
                <TableCell>
                  {new Date(booking.endDateTime + "Z").toLocaleString()}
                </TableCell>
                <TableCell>{booking.status}</TableCell>
                <TableCell align="right">
                  <Button
                    color="error"
                    variant="outlined"
                    disabled={booking.status === 2}
                    onClick={() => handleCancel(booking.id)}
                  >
                    Cancel
                  </Button>
                </TableCell>
              </TableRow>
            ))}

            {bookings.length === 0 && (
              <TableRow>
                <TableCell colSpan={5} align="center">
                  No bookings found.
                </TableCell>
              </TableRow>
            )}
          </TableBody>
        </Table>
      </TableContainer>
    </Box>
  );
}
