namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1797 = Foo of Foo1796 | Bar

[<RequireQualifiedAccess>]
module Foo1797 =
    let foo: Foo1797 = Foo1797.Foo Foo1796.foo
