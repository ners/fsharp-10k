namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2840 = Foo of Foo2839 | Bar

[<RequireQualifiedAccess>]
module Foo2840 =
    let foo: Foo2840 = Foo2840.Foo Foo2839.foo
