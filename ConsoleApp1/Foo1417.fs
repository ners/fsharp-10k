namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1417 = Foo of Foo1416 | Bar

[<RequireQualifiedAccess>]
module Foo1417 =
    let foo: Foo1417 = Foo1417.Foo Foo1416.foo
