namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2633 = Foo of Foo2632 | Bar

[<RequireQualifiedAccess>]
module Foo2633 =
    let foo: Foo2633 = Foo2633.Foo Foo2632.foo
