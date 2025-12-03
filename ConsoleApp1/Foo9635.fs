namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9635 = Foo of Foo9634 | Bar

[<RequireQualifiedAccess>]
module Foo9635 =
    let foo: Foo9635 = Foo9635.Foo Foo9634.foo
