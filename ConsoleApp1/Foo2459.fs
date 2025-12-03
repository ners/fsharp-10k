namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2459 = Foo of Foo2458 | Bar

[<RequireQualifiedAccess>]
module Foo2459 =
    let foo: Foo2459 = Foo2459.Foo Foo2458.foo
