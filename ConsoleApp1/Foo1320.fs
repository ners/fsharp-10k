namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1320 = Foo of Foo1319 | Bar

[<RequireQualifiedAccess>]
module Foo1320 =
    let foo: Foo1320 = Foo1320.Foo Foo1319.foo
