namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1484 = Foo of Foo1483 | Bar

[<RequireQualifiedAccess>]
module Foo1484 =
    let foo: Foo1484 = Foo1484.Foo Foo1483.foo
