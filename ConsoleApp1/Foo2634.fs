namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2634 = Foo of Foo2633 | Bar

[<RequireQualifiedAccess>]
module Foo2634 =
    let foo: Foo2634 = Foo2634.Foo Foo2633.foo
