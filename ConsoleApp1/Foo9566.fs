namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9566 = Foo of Foo9565 | Bar

[<RequireQualifiedAccess>]
module Foo9566 =
    let foo: Foo9566 = Foo9566.Foo Foo9565.foo
