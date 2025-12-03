namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2697 = Foo of Foo2696 | Bar

[<RequireQualifiedAccess>]
module Foo2697 =
    let foo: Foo2697 = Foo2697.Foo Foo2696.foo
