namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3795 = Foo of Foo3794 | Bar

[<RequireQualifiedAccess>]
module Foo3795 =
    let foo: Foo3795 = Foo3795.Foo Foo3794.foo
