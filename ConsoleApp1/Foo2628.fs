namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2628 = Foo of Foo2627 | Bar

[<RequireQualifiedAccess>]
module Foo2628 =
    let foo: Foo2628 = Foo2628.Foo Foo2627.foo
