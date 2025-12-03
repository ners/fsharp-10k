namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9524 = Foo of Foo9523 | Bar

[<RequireQualifiedAccess>]
module Foo9524 =
    let foo: Foo9524 = Foo9524.Foo Foo9523.foo
