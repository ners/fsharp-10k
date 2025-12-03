namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2681 = Foo of Foo2680 | Bar

[<RequireQualifiedAccess>]
module Foo2681 =
    let foo: Foo2681 = Foo2681.Foo Foo2680.foo
