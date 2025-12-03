namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9674 = Foo of Foo9673 | Bar

[<RequireQualifiedAccess>]
module Foo9674 =
    let foo: Foo9674 = Foo9674.Foo Foo9673.foo
