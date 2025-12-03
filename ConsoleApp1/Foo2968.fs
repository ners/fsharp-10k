namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2968 = Foo of Foo2967 | Bar

[<RequireQualifiedAccess>]
module Foo2968 =
    let foo: Foo2968 = Foo2968.Foo Foo2967.foo
