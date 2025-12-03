namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9479 = Foo of Foo9478 | Bar

[<RequireQualifiedAccess>]
module Foo9479 =
    let foo: Foo9479 = Foo9479.Foo Foo9478.foo
