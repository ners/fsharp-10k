namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1318 = Foo of Foo1317 | Bar

[<RequireQualifiedAccess>]
module Foo1318 =
    let foo: Foo1318 = Foo1318.Foo Foo1317.foo
