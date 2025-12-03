namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1972 = Foo of Foo1971 | Bar

[<RequireQualifiedAccess>]
module Foo1972 =
    let foo: Foo1972 = Foo1972.Foo Foo1971.foo
