namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1096 = Foo of Foo1095 | Bar

[<RequireQualifiedAccess>]
module Foo1096 =
    let foo: Foo1096 = Foo1096.Foo Foo1095.foo
