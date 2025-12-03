namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1351 = Foo of Foo1350 | Bar

[<RequireQualifiedAccess>]
module Foo1351 =
    let foo: Foo1351 = Foo1351.Foo Foo1350.foo
