namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1227 = Foo of Foo1226 | Bar

[<RequireQualifiedAccess>]
module Foo1227 =
    let foo: Foo1227 = Foo1227.Foo Foo1226.foo
