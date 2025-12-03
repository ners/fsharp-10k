namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9980 = Foo of Foo9979 | Bar

[<RequireQualifiedAccess>]
module Foo9980 =
    let foo: Foo9980 = Foo9980.Foo Foo9979.foo
