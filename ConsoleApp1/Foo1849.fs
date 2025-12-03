namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1849 = Foo of Foo1848 | Bar

[<RequireQualifiedAccess>]
module Foo1849 =
    let foo: Foo1849 = Foo1849.Foo Foo1848.foo
