namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9376 = Foo of Foo9375 | Bar

[<RequireQualifiedAccess>]
module Foo9376 =
    let foo: Foo9376 = Foo9376.Foo Foo9375.foo
