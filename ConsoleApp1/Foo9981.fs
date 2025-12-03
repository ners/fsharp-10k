namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9981 = Foo of Foo9980 | Bar

[<RequireQualifiedAccess>]
module Foo9981 =
    let foo: Foo9981 = Foo9981.Foo Foo9980.foo
