namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2527 = Foo of Foo2526 | Bar

[<RequireQualifiedAccess>]
module Foo2527 =
    let foo: Foo2527 = Foo2527.Foo Foo2526.foo
