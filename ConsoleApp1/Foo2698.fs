namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2698 = Foo of Foo2697 | Bar

[<RequireQualifiedAccess>]
module Foo2698 =
    let foo: Foo2698 = Foo2698.Foo Foo2697.foo
