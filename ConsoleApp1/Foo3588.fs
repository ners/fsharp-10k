namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3588 = Foo of Foo3587 | Bar

[<RequireQualifiedAccess>]
module Foo3588 =
    let foo: Foo3588 = Foo3588.Foo Foo3587.foo
