namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1782 = Foo of Foo1781 | Bar

[<RequireQualifiedAccess>]
module Foo1782 =
    let foo: Foo1782 = Foo1782.Foo Foo1781.foo
