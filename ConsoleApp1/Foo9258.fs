namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9258 = Foo of Foo9257 | Bar

[<RequireQualifiedAccess>]
module Foo9258 =
    let foo: Foo9258 = Foo9258.Foo Foo9257.foo
