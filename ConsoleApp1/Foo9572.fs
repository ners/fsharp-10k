namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9572 = Foo of Foo9571 | Bar

[<RequireQualifiedAccess>]
module Foo9572 =
    let foo: Foo9572 = Foo9572.Foo Foo9571.foo
