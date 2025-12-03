namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1771 = Foo of Foo1770 | Bar

[<RequireQualifiedAccess>]
module Foo1771 =
    let foo: Foo1771 = Foo1771.Foo Foo1770.foo
