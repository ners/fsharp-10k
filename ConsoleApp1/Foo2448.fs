namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2448 = Foo of Foo2447 | Bar

[<RequireQualifiedAccess>]
module Foo2448 =
    let foo: Foo2448 = Foo2448.Foo Foo2447.foo
