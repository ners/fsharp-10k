namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1884 = Foo of Foo1883 | Bar

[<RequireQualifiedAccess>]
module Foo1884 =
    let foo: Foo1884 = Foo1884.Foo Foo1883.foo
