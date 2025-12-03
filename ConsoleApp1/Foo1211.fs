namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1211 = Foo of Foo1210 | Bar

[<RequireQualifiedAccess>]
module Foo1211 =
    let foo: Foo1211 = Foo1211.Foo Foo1210.foo
