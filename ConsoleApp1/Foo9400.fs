namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9400 = Foo of Foo9399 | Bar

[<RequireQualifiedAccess>]
module Foo9400 =
    let foo: Foo9400 = Foo9400.Foo Foo9399.foo
