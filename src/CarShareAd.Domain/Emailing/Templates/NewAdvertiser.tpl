<h1
	style="font-size: 40px;  font-family: Arial, sans-serif;  color: #00044a;  font-weight: bold;  line-height: 1.2; margin-top: 50px;">
	{{model.title}}</h1>
<p style="font-size: 24px; font-family: Arial, sans-serif;  color: #00044a;">
	<strong>Hi {{model.name}},</strong></p>
<p style="font-size: 18px; font-family: Arial, sans-serif;  color: #666; margin-top: 20px; margin-bottom: 20px;">
	Kindly login to CarShareAd portal at {{model.portal}} and reset your password
</p>
<p style=" margin-top: 30px; margin-bottom: 30px;">
	<div>
		<table border="100%" cellpadding="0" cellspacing="0" style=" border-collapse: separate; vertical-align: top; mso-table-lspace: 0pt; mso-table-rspace: 0pt; width: 100%;">
			<tbody>
				<tr style="text-align: center">
					<td style="vertical-align: top;">
						<p style="font-size: 13px; font-family: Arial, sans-serif; color: #777777; margin: 0; margin-top: 30px;">User Name</p>
						<p style="font-size: 21px; font-family: Arial, sans-serif; color: #444444; margin-bottom: 30px; margin-top: 6px;">{{model.email}}</p>
					</td>
					<td style="vertical-align: top;">
						<p style="font-size: 13px; font-family: Arial, sans-serif; color: #777777; margin: 0; margin-top: 30px;">Password</p>
						<p style="font-size: 21px; font-family: Arial, sans-serif; color: #444444; margin-bottom: 30px; margin-top: 6px;">{{model.password}}</p>
					</td>
				</tr>
			</tbody>
		</table>	
	</div>
</p>