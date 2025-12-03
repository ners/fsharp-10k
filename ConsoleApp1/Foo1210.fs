namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1210 = Foo of Foo1209 | Bar

[<RequireQualifiedAccess>]
module Foo1210 =
    let foo: Foo1210 = Foo1210.Foo Foo1209.foo
