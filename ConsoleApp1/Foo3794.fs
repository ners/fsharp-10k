namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3794 = Foo of Foo3793 | Bar

[<RequireQualifiedAccess>]
module Foo3794 =
    let foo: Foo3794 = Foo3794.Foo Foo3793.foo
