import { useState } from "react";
import dayjs from "dayjs";
import { createBooking } from "../api/bookingApi";

import { Box, Button, Grid, TextField, Typography, Alert } from "@mui/material";

import { DateTimePicker } from "@mui/x-date-pickers/DateTimePicker";

export default function BookingForm() {
  const [form, setForm] = useState({
    resourceId: "",
    userId: "",
    startDateTime: dayjs(),
    endDateTime: dayjs().add(1, "hour"),
  });

  const [message, setMessage] = useState("");
  const [messageType, setMessageType] = useState("success");

  const handleSubmit = async (e) => {
    e.preventDefault();

    try {
      const request = {
        resourceId: form.resourceId,
        userId: form.userId,
        startDateTime: form.startDateTime.toISOString(),
        endDateTime: form.endDateTime.toISOString(),
      };

      console.log("Request:", request);

      await createBooking(request);

      setMessageType("success");
      setMessage("Booking created successfully.");

      setForm({
        resourceId: "",
        userId: "",
        startDateTime: dayjs(),
        endDateTime: dayjs().add(1, "hour"),
      });
    } catch (error) {
      setMessageType("error");
      setMessage(error.response?.data?.message || "Something went wrong.");
    }
  };

  return (
    <Box component="form" onSubmit={handleSubmit}>
      <Typography variant="h6" fontWeight="bold" mb={2}>
        Create Booking
      </Typography>

      {message && (
        <Alert severity={messageType} sx={{ mb: 2 }}>
          {message}
        </Alert>
      )}

      <Grid container spacing={2}>
        <Grid size={{ xs: 12, md: 6 }}>
          <TextField
            fullWidth
            label="Resource ID"
            value={form.resourceId}
            onChange={(e) =>
              setForm((prev) => ({
                ...prev,
                resourceId: e.target.value,
              }))
            }
          />
        </Grid>

        <Grid size={{ xs: 12, md: 6 }}>
          <TextField
            fullWidth
            label="User ID"
            value={form.userId}
            onChange={(e) =>
              setForm((prev) => ({
                ...prev,
                userId: e.target.value,
              }))
            }
          />
        </Grid>

        <Grid size={{ xs: 12, md: 6 }}>
          <DateTimePicker
            label="Start Date & Time"
            value={form.startDateTime}
            onChange={(value) =>
              setForm((prev) => ({
                ...prev,
                startDateTime: value,
              }))
            }
            slotProps={{
              textField: {
                fullWidth: true,
              },
            }}
          />
        </Grid>

        <Grid size={{ xs: 12, md: 6 }}>
          <DateTimePicker
            label="End Date & Time"
            value={form.endDateTime}
            onChange={(value) =>
              setForm((prev) => ({
                ...prev,
                endDateTime: value,
              }))
            }
            slotProps={{
              textField: {
                fullWidth: true,
              },
            }}
          />
        </Grid>

        <Grid size={12}>
          <Button type="submit" variant="contained" fullWidth size="large">
            Create Booking
          </Button>
        </Grid>
      </Grid>
    </Box>
  );
}
