namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2969 = Foo of Foo2968 | Bar

[<RequireQualifiedAccess>]
module Foo2969 =
    let foo: Foo2969 = Foo2969.Foo Foo2968.foo
