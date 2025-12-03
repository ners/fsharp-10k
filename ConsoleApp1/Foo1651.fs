namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1651 = Foo of Foo1650 | Bar

[<RequireQualifiedAccess>]
module Foo1651 =
    let foo: Foo1651 = Foo1651.Foo Foo1650.foo
