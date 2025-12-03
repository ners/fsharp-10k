namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9740 = Foo of Foo9739 | Bar

[<RequireQualifiedAccess>]
module Foo9740 =
    let foo: Foo9740 = Foo9740.Foo Foo9739.foo
