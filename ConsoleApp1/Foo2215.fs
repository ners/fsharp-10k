namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2215 = Foo of Foo2214 | Bar

[<RequireQualifiedAccess>]
module Foo2215 =
    let foo: Foo2215 = Foo2215.Foo Foo2214.foo
