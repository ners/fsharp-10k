namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2582 = Foo of Foo2581 | Bar

[<RequireQualifiedAccess>]
module Foo2582 =
    let foo: Foo2582 = Foo2582.Foo Foo2581.foo
