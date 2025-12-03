namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1815 = Foo of Foo1814 | Bar

[<RequireQualifiedAccess>]
module Foo1815 =
    let foo: Foo1815 = Foo1815.Foo Foo1814.foo
