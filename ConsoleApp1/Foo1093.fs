namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1093 = Foo of Foo1092 | Bar

[<RequireQualifiedAccess>]
module Foo1093 =
    let foo: Foo1093 = Foo1093.Foo Foo1092.foo
