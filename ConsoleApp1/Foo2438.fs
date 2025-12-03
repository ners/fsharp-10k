namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2438 = Foo of Foo2437 | Bar

[<RequireQualifiedAccess>]
module Foo2438 =
    let foo: Foo2438 = Foo2438.Foo Foo2437.foo
