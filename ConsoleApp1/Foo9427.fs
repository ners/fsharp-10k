namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9427 = Foo of Foo9426 | Bar

[<RequireQualifiedAccess>]
module Foo9427 =
    let foo: Foo9427 = Foo9427.Foo Foo9426.foo
