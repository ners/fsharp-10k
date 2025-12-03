namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1781 = Foo of Foo1780 | Bar

[<RequireQualifiedAccess>]
module Foo1781 =
    let foo: Foo1781 = Foo1781.Foo Foo1780.foo
