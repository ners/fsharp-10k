namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1973 = Foo of Foo1972 | Bar

[<RequireQualifiedAccess>]
module Foo1973 =
    let foo: Foo1973 = Foo1973.Foo Foo1972.foo
