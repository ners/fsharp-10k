namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3842 = Foo of Foo3841 | Bar

[<RequireQualifiedAccess>]
module Foo3842 =
    let foo: Foo3842 = Foo3842.Foo Foo3841.foo
