namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1584 = Foo of Foo1583 | Bar

[<RequireQualifiedAccess>]
module Foo1584 =
    let foo: Foo1584 = Foo1584.Foo Foo1583.foo
