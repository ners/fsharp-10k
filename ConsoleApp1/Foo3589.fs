namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3589 = Foo of Foo3588 | Bar

[<RequireQualifiedAccess>]
module Foo3589 =
    let foo: Foo3589 = Foo3589.Foo Foo3588.foo
