namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1111 = Foo of Foo1110 | Bar

[<RequireQualifiedAccess>]
module Foo1111 =
    let foo: Foo1111 = Foo1111.Foo Foo1110.foo
