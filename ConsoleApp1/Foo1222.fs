namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1222 = Foo of Foo1221 | Bar

[<RequireQualifiedAccess>]
module Foo1222 =
    let foo: Foo1222 = Foo1222.Foo Foo1221.foo
