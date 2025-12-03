namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1319 = Foo of Foo1318 | Bar

[<RequireQualifiedAccess>]
module Foo1319 =
    let foo: Foo1319 = Foo1319.Foo Foo1318.foo
