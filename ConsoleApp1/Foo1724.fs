namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1724 = Foo of Foo1723 | Bar

[<RequireQualifiedAccess>]
module Foo1724 =
    let foo: Foo1724 = Foo1724.Foo Foo1723.foo
