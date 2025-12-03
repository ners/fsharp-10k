namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1977 = Foo of Foo1976 | Bar

[<RequireQualifiedAccess>]
module Foo1977 =
    let foo: Foo1977 = Foo1977.Foo Foo1976.foo
