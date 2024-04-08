<p style="font-size: 24px; font-family: Arial, sans-serif;  color: #00044a;">
	<strong>Hi {{model.advertiserName}},</strong></p>
<p style="font-size: 18px; font-family: Arial, sans-serif;  color: #666; margin-top: 20px; margin-bottom: 20px;">
	A new lead shown interets with your product / service, kindly check details below or at our portal {{model.portalUrl}}
</p>
<p style=" margin-top: 30px; margin-bottom: 30px;">
	<div>
		<table border="0" cellpadding="0" cellspacing="0" style=" border-collapse: separate; vertical-align: top; mso-table-lspace: 0pt; mso-table-rspace: 0pt; width: 100%;">
			<tbody>
				<tr style="text-align: center">
					<td style="vertical-align: top;">
						<p style="font-size: 13px; font-family: Arial, sans-serif; color: #777777; margin: 0; margin-top: 30px;">Lead Name</p>
						<p style="font-size: 21px; font-family: Arial, sans-serif; color: #444444; margin-bottom: 30px; margin-top: 6px;">{{model.leadName}}</p>
					</td>
					<td style="vertical-align: top;">
						<p style="font-size: 13px; font-family: Arial, sans-serif; color: #777777; margin: 0; margin-top: 30px;">Phone Number</p>
						<p style="font-size: 21px; font-family: Arial, sans-serif; color: #444444; margin-bottom: 30px; margin-top: 6px;">{{model.phone}}</p>
					</td>
					<td style="vertical-align: top;">
						<p style="font-size: 13px; font-family: Arial, sans-serif; color: #777777; margin: 0; margin-top: 30px;">Email</p>
						<p style="font-size: 21px; font-family: Arial, sans-serif; color: #444444; margin-bottom: 30px; margin-top: 6px;">{{model.email}}</p>
					</td>
					<td style="vertical-align: top;">
						<p style="font-size: 13px; font-family: Arial, sans-serif; color: #777777; margin: 0; margin-top: 30px;">Notes</p>
						<p style="font-size: 21px; font-family: Arial, sans-serif; color: #444444; margin-bottom: 30px; margin-top: 6px;">{{model.notes}}</p>
					</td>
				</tr>
			</tbody>
		</table>	
	</div>
</p>