namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1185 = Foo of Foo1184 | Bar

[<RequireQualifiedAccess>]
module Foo1185 =
    let foo: Foo1185 = Foo1185.Foo Foo1184.foo
