namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9574 = Foo of Foo9573 | Bar

[<RequireQualifiedAccess>]
module Foo9574 =
    let foo: Foo9574 = Foo9574.Foo Foo9573.foo
