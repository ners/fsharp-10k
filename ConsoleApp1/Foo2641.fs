namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2641 = Foo of Foo2640 | Bar

[<RequireQualifiedAccess>]
module Foo2641 =
    let foo: Foo2641 = Foo2641.Foo Foo2640.foo
