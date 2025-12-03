namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1604 = Foo of Foo1603 | Bar

[<RequireQualifiedAccess>]
module Foo1604 =
    let foo: Foo1604 = Foo1604.Foo Foo1603.foo
