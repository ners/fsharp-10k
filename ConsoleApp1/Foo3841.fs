namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3841 = Foo of Foo3840 | Bar

[<RequireQualifiedAccess>]
module Foo3841 =
    let foo: Foo3841 = Foo3841.Foo Foo3840.foo
