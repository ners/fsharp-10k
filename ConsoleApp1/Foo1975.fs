namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1975 = Foo of Foo1974 | Bar

[<RequireQualifiedAccess>]
module Foo1975 =
    let foo: Foo1975 = Foo1975.Foo Foo1974.foo
