// Sinh từ PreRotation trong tệp FBX Mixamo (bộ xương mixamorig, Without Skin). Không sửa tay.
using System.Collections.Generic;
using UnityEngine;

namespace LacKiem.EditorTools
{
    /// <summary>
    /// Góc xoay cục bộ của từng xương Mixamo ở tư thế chữ T (không gian Unity), khóa là tên xương bỏ tiền tố "mixamorigN:".
    /// Tệp Mixamo tải kiểu Without Skin không mang tư thế chữ T, nên Unity lấy tư thế khung đầu của clip làm chuẩn cho avatar và
    /// retarget lệch (La Hán Quyền từng đấm ra sau lưng). CharacterImport ghi bảng này vào humanDescription.skeleton.
    /// </summary>
    static class MixamoTPose
    {
        public static readonly Dictionary<string, Quaternion> ROT = new Dictionary<string, Quaternion>
        {
            ["Head"] = new Quaternion(0.000000f, 0.000000f, 0.000000f, 1.000000f),
            ["HeadTop_End"] = new Quaternion(0.000000f, 0.000000f, 0.000000f, 1.000000f),
            ["Hips"] = new Quaternion(0.000000f, 1.000000f, 0.000000f, 0.000000f),
            ["LeftArm"] = new Quaternion(0.099500f, -0.001748f, -0.017475f, 0.994883f),
            ["LeftFoot"] = new Quaternion(-0.514172f, 0.082754f, 0.049928f, 0.852224f),
            ["LeftForeArm"] = new Quaternion(0.042509f, 0.002662f, 0.062448f, 0.997139f),
            ["LeftHand"] = new Quaternion(-0.057632f, -0.095611f, -0.001458f, 0.993748f),
            ["LeftHandIndex1"] = new Quaternion(-0.015424f, -0.001132f, 0.073155f, 0.997201f),
            ["LeftHandIndex2"] = new Quaternion(-0.061775f, 0.000000f, 0.000000f, 0.998090f),
            ["LeftHandIndex3"] = new Quaternion(0.007867f, 0.000000f, 0.000000f, 0.999969f),
            ["LeftHandIndex4"] = new Quaternion(0.000000f, 0.000000f, 0.000000f, 1.000000f),
            ["LeftHandMiddle1"] = new Quaternion(-0.003192f, -0.000007f, 0.002187f, 0.999993f),
            ["LeftHandMiddle2"] = new Quaternion(-0.097132f, 0.000000f, 0.000000f, 0.995271f),
            ["LeftHandMiddle3"] = new Quaternion(0.030158f, 0.000000f, 0.000000f, 0.999545f),
            ["LeftHandMiddle4"] = new Quaternion(0.000000f, 0.000000f, 0.000000f, 1.000000f),
            ["LeftHandPinky1"] = new Quaternion(-0.059613f, 0.001200f, -0.020087f, 0.998019f),
            ["LeftHandPinky2"] = new Quaternion(-0.079511f, 0.000000f, 0.000000f, 0.996834f),
            ["LeftHandPinky3"] = new Quaternion(0.147424f, 0.000000f, 0.000000f, 0.989073f),
            ["LeftHandPinky4"] = new Quaternion(0.000000f, 0.000000f, 0.000000f, 1.000000f),
            ["LeftHandRing1"] = new Quaternion(-0.079660f, 0.001693f, -0.021179f, 0.996596f),
            ["LeftHandRing2"] = new Quaternion(-0.030510f, 0.000000f, 0.000000f, 0.999534f),
            ["LeftHandRing3"] = new Quaternion(0.132253f, 0.000000f, 0.000000f, 0.991216f),
            ["LeftHandRing4"] = new Quaternion(0.000000f, 0.000000f, 0.000000f, 1.000000f),
            ["LeftHandThumb1"] = new Quaternion(-0.152076f, -0.044061f, 0.274775f, 0.948383f),
            ["LeftHandThumb2"] = new Quaternion(-0.045468f, 0.000000f, 0.000000f, 0.998966f),
            ["LeftHandThumb3"] = new Quaternion(0.036650f, 0.000000f, 0.000000f, 0.999328f),
            ["LeftHandThumb4"] = new Quaternion(0.000000f, 0.000000f, 0.000000f, 1.000000f),
            ["LeftLeg"] = new Quaternion(-0.005690f, 0.000103f, -0.018092f, 0.999820f),
            ["LeftShoulder"] = new Quaternion(0.552255f, 0.437839f, 0.566749f, -0.426739f),
            ["LeftToeBase"] = new Quaternion(-0.292511f, 0.032858f, 0.010057f, 0.955645f),
            ["LeftToe_End"] = new Quaternion(0.000000f, 0.000000f, 0.000000f, 1.000000f),
            ["LeftUpLeg"] = new Quaternion(0.001921f, 0.041588f, 0.998069f, -0.046097f),
            ["Neck"] = new Quaternion(-0.047468f, 0.000000f, 0.000000f, 0.998873f),
            ["RightArm"] = new Quaternion(0.099502f, 0.001755f, 0.017548f, 0.994881f),
            ["RightFoot"] = new Quaternion(-0.523048f, -0.080066f, -0.049437f, 0.847093f),
            ["RightForeArm"] = new Quaternion(0.043102f, -0.002437f, -0.056391f, 0.997475f),
            ["RightHand"] = new Quaternion(-0.056899f, 0.096610f, -0.013380f, 0.993605f),
            ["RightHandIndex1"] = new Quaternion(-0.017694f, 0.000615f, -0.034704f, 0.999241f),
            ["RightHandIndex2"] = new Quaternion(-0.063744f, 0.000000f, 0.000000f, 0.997966f),
            ["RightHandIndex3"] = new Quaternion(-0.005095f, 0.000000f, 0.000000f, 0.999987f),
            ["RightHandIndex4"] = new Quaternion(0.000000f, 0.000000f, 0.000000f, 1.000000f),
            ["RightHandMiddle1"] = new Quaternion(-0.033926f, -0.000035f, 0.001035f, 0.999424f),
            ["RightHandMiddle2"] = new Quaternion(-0.066676f, 0.000000f, 0.000000f, 0.997775f),
            ["RightHandMiddle3"] = new Quaternion(0.038154f, 0.000000f, 0.000000f, 0.999272f),
            ["RightHandMiddle4"] = new Quaternion(0.000000f, 0.000000f, 0.000000f, 1.000000f),
            ["RightHandPinky1"] = new Quaternion(-0.050839f, -0.002140f, 0.042009f, 0.997821f),
            ["RightHandPinky2"] = new Quaternion(-0.096649f, 0.000000f, 0.000000f, 0.995319f),
            ["RightHandPinky3"] = new Quaternion(0.057145f, 0.000000f, 0.000000f, 0.998366f),
            ["RightHandPinky4"] = new Quaternion(0.000000f, 0.000000f, 0.000000f, 1.000000f),
            ["RightHandRing1"] = new Quaternion(-0.080506f, -0.003469f, 0.042915f, 0.995824f),
            ["RightHandRing2"] = new Quaternion(-0.028683f, 0.000000f, 0.000000f, 0.999589f),
            ["RightHandRing3"] = new Quaternion(0.100996f, 0.000000f, 0.000000f, 0.994887f),
            ["RightHandRing4"] = new Quaternion(0.000000f, 0.000000f, 0.000000f, 1.000000f),
            ["RightHandThumb1"] = new Quaternion(-0.147326f, 0.044379f, -0.284995f, 0.946099f),
            ["RightHandThumb2"] = new Quaternion(-0.051390f, 0.000000f, 0.000000f, 0.998679f),
            ["RightHandThumb3"] = new Quaternion(0.011425f, 0.000000f, 0.000000f, 0.999935f),
            ["RightHandThumb4"] = new Quaternion(0.000000f, 0.000000f, 0.000000f, 1.000000f),
            ["RightLeg"] = new Quaternion(-0.002187f, -0.000040f, 0.018103f, 0.999834f),
            ["RightShoulder"] = new Quaternion(-0.552825f, 0.437392f, 0.566271f, 0.427095f),
            ["RightToeBase"] = new Quaternion(-0.287428f, -0.038070f, -0.011434f, 0.956977f),
            ["RightToe_End"] = new Quaternion(0.000000f, 0.000000f, 0.000000f, 1.000000f),
            ["RightUpLeg"] = new Quaternion(-0.001989f, 0.043085f, 0.998006f, 0.046082f),
            ["Spine"] = new Quaternion(0.047468f, 0.000000f, 0.000000f, 0.998873f),
            ["Spine1"] = new Quaternion(0.000000f, 0.000000f, 0.000000f, 1.000000f),
            ["Spine2"] = new Quaternion(0.000000f, 0.000000f, 0.000000f, 1.000000f),
        };
    }
}
