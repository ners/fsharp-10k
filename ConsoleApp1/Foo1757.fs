namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1757 = Foo of Foo1756 | Bar

[<RequireQualifiedAccess>]
module Foo1757 =
    let foo: Foo1757 = Foo1757.Foo Foo1756.foo
