namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9632 = Foo of Foo9631 | Bar

[<RequireQualifiedAccess>]
module Foo9632 =
    let foo: Foo9632 = Foo9632.Foo Foo9631.foo
