namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3550 = Foo of Foo3549 | Bar

[<RequireQualifiedAccess>]
module Foo3550 =
    let foo: Foo3550 = Foo3550.Foo Foo3549.foo
