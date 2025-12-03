namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1622 = Foo of Foo1621 | Bar

[<RequireQualifiedAccess>]
module Foo1622 =
    let foo: Foo1622 = Foo1622.Foo Foo1621.foo
