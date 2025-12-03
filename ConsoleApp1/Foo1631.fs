namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1631 = Foo of Foo1630 | Bar

[<RequireQualifiedAccess>]
module Foo1631 =
    let foo: Foo1631 = Foo1631.Foo Foo1630.foo
