namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1212 = Foo of Foo1211 | Bar

[<RequireQualifiedAccess>]
module Foo1212 =
    let foo: Foo1212 = Foo1212.Foo Foo1211.foo
