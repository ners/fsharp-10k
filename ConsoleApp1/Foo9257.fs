namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9257 = Foo of Foo9256 | Bar

[<RequireQualifiedAccess>]
module Foo9257 =
    let foo: Foo9257 = Foo9257.Foo Foo9256.foo
