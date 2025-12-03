namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9333 = Foo of Foo9332 | Bar

[<RequireQualifiedAccess>]
module Foo9333 =
    let foo: Foo9333 = Foo9333.Foo Foo9332.foo
