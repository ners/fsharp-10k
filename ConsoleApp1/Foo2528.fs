namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2528 = Foo of Foo2527 | Bar

[<RequireQualifiedAccess>]
module Foo2528 =
    let foo: Foo2528 = Foo2528.Foo Foo2527.foo
