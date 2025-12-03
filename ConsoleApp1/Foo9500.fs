namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9500 = Foo of Foo9499 | Bar

[<RequireQualifiedAccess>]
module Foo9500 =
    let foo: Foo9500 = Foo9500.Foo Foo9499.foo
