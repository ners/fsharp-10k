namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1478 = Foo of Foo1477 | Bar

[<RequireQualifiedAccess>]
module Foo1478 =
    let foo: Foo1478 = Foo1478.Foo Foo1477.foo
