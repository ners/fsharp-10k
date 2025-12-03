namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1974 = Foo of Foo1973 | Bar

[<RequireQualifiedAccess>]
module Foo1974 =
    let foo: Foo1974 = Foo1974.Foo Foo1973.foo
