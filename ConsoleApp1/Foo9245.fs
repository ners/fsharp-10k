namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9245 = Foo of Foo9244 | Bar

[<RequireQualifiedAccess>]
module Foo9245 =
    let foo: Foo9245 = Foo9245.Foo Foo9244.foo
