namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1258 = Foo of Foo1257 | Bar

[<RequireQualifiedAccess>]
module Foo1258 =
    let foo: Foo1258 = Foo1258.Foo Foo1257.foo
