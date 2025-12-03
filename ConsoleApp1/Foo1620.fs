namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1620 = Foo of Foo1619 | Bar

[<RequireQualifiedAccess>]
module Foo1620 =
    let foo: Foo1620 = Foo1620.Foo Foo1619.foo
