namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1383 = Foo of Foo1382 | Bar

[<RequireQualifiedAccess>]
module Foo1383 =
    let foo: Foo1383 = Foo1383.Foo Foo1382.foo
