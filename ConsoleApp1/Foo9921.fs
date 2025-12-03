namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9921 = Foo of Foo9920 | Bar

[<RequireQualifiedAccess>]
module Foo9921 =
    let foo: Foo9921 = Foo9921.Foo Foo9920.foo
