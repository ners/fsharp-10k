namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1581 = Foo of Foo1580 | Bar

[<RequireQualifiedAccess>]
module Foo1581 =
    let foo: Foo1581 = Foo1581.Foo Foo1580.foo
