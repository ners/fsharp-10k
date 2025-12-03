namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2731 = Foo of Foo2730 | Bar

[<RequireQualifiedAccess>]
module Foo2731 =
    let foo: Foo2731 = Foo2731.Foo Foo2730.foo
