namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9399 = Foo of Foo9398 | Bar

[<RequireQualifiedAccess>]
module Foo9399 =
    let foo: Foo9399 = Foo9399.Foo Foo9398.foo
