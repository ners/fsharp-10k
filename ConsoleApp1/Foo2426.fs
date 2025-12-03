namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2426 = Foo of Foo2425 | Bar

[<RequireQualifiedAccess>]
module Foo2426 =
    let foo: Foo2426 = Foo2426.Foo Foo2425.foo
