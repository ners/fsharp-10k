namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3909 = Foo of Foo3908 | Bar

[<RequireQualifiedAccess>]
module Foo3909 =
    let foo: Foo3909 = Foo3909.Foo Foo3908.foo
