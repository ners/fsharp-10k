namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1713 = Foo of Foo1712 | Bar

[<RequireQualifiedAccess>]
module Foo1713 =
    let foo: Foo1713 = Foo1713.Foo Foo1712.foo
