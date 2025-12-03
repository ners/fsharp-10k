namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9675 = Foo of Foo9674 | Bar

[<RequireQualifiedAccess>]
module Foo9675 =
    let foo: Foo9675 = Foo9675.Foo Foo9674.foo
