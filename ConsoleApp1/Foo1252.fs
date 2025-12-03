namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1252 = Foo of Foo1251 | Bar

[<RequireQualifiedAccess>]
module Foo1252 =
    let foo: Foo1252 = Foo1252.Foo Foo1251.foo
