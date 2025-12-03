namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1850 = Foo of Foo1849 | Bar

[<RequireQualifiedAccess>]
module Foo1850 =
    let foo: Foo1850 = Foo1850.Foo Foo1849.foo
