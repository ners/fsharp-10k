namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1770 = Foo of Foo1769 | Bar

[<RequireQualifiedAccess>]
module Foo1770 =
    let foo: Foo1770 = Foo1770.Foo Foo1769.foo
