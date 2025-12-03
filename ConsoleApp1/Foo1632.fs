namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1632 = Foo of Foo1631 | Bar

[<RequireQualifiedAccess>]
module Foo1632 =
    let foo: Foo1632 = Foo1632.Foo Foo1631.foo
