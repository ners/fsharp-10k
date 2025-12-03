namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1228 = Foo of Foo1227 | Bar

[<RequireQualifiedAccess>]
module Foo1228 =
    let foo: Foo1228 = Foo1228.Foo Foo1227.foo
