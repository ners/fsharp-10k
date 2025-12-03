namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1253 = Foo of Foo1252 | Bar

[<RequireQualifiedAccess>]
module Foo1253 =
    let foo: Foo1253 = Foo1253.Foo Foo1252.foo
