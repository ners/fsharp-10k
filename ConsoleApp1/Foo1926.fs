namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1926 = Foo of Foo1925 | Bar

[<RequireQualifiedAccess>]
module Foo1926 =
    let foo: Foo1926 = Foo1926.Foo Foo1925.foo
