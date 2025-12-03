namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1094 = Foo of Foo1093 | Bar

[<RequireQualifiedAccess>]
module Foo1094 =
    let foo: Foo1094 = Foo1094.Foo Foo1093.foo
