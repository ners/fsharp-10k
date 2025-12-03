namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1805 = Foo of Foo1804 | Bar

[<RequireQualifiedAccess>]
module Foo1805 =
    let foo: Foo1805 = Foo1805.Foo Foo1804.foo
