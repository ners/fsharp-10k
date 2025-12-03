namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2605 = Foo of Foo2604 | Bar

[<RequireQualifiedAccess>]
module Foo2605 =
    let foo: Foo2605 = Foo2605.Foo Foo2604.foo
