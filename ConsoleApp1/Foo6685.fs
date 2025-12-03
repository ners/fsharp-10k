namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6685 = Foo of Foo6684 | Bar

[<RequireQualifiedAccess>]
module Foo6685 =
    let foo: Foo6685 = Foo6685.Foo Foo6684.foo
