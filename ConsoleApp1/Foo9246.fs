namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9246 = Foo of Foo9245 | Bar

[<RequireQualifiedAccess>]
module Foo9246 =
    let foo: Foo9246 = Foo9246.Foo Foo9245.foo
