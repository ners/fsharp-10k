namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1083 = Foo of Foo1082 | Bar

[<RequireQualifiedAccess>]
module Foo1083 =
    let foo: Foo1083 = Foo1083.Foo Foo1082.foo
