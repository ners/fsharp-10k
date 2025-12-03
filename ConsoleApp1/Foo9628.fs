namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9628 = Foo of Foo9627 | Bar

[<RequireQualifiedAccess>]
module Foo9628 =
    let foo: Foo9628 = Foo9628.Foo Foo9627.foo
