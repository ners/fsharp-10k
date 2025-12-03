namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1586 = Foo of Foo1585 | Bar

[<RequireQualifiedAccess>]
module Foo1586 =
    let foo: Foo1586 = Foo1586.Foo Foo1585.foo
