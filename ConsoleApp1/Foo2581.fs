namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2581 = Foo of Foo2580 | Bar

[<RequireQualifiedAccess>]
module Foo2581 =
    let foo: Foo2581 = Foo2581.Foo Foo2580.foo
