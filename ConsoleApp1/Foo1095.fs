namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1095 = Foo of Foo1094 | Bar

[<RequireQualifiedAccess>]
module Foo1095 =
    let foo: Foo1095 = Foo1095.Foo Foo1094.foo
