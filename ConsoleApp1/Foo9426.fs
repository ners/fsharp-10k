namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9426 = Foo of Foo9425 | Bar

[<RequireQualifiedAccess>]
module Foo9426 =
    let foo: Foo9426 = Foo9426.Foo Foo9425.foo
