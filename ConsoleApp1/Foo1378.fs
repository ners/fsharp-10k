namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1378 = Foo of Foo1377 | Bar

[<RequireQualifiedAccess>]
module Foo1378 =
    let foo: Foo1378 = Foo1378.Foo Foo1377.foo
