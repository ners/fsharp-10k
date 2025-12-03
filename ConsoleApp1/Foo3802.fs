namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3802 = Foo of Foo3801 | Bar

[<RequireQualifiedAccess>]
module Foo3802 =
    let foo: Foo3802 = Foo3802.Foo Foo3801.foo
