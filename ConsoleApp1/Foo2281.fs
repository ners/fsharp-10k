namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2281 = Foo of Foo2280 | Bar

[<RequireQualifiedAccess>]
module Foo2281 =
    let foo: Foo2281 = Foo2281.Foo Foo2280.foo
