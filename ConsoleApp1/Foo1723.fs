namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1723 = Foo of Foo1722 | Bar

[<RequireQualifiedAccess>]
module Foo1723 =
    let foo: Foo1723 = Foo1723.Foo Foo1722.foo
