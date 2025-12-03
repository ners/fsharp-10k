namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9658 = Foo of Foo9657 | Bar

[<RequireQualifiedAccess>]
module Foo9658 =
    let foo: Foo9658 = Foo9658.Foo Foo9657.foo
