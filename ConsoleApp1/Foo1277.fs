namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1277 = Foo of Foo1276 | Bar

[<RequireQualifiedAccess>]
module Foo1277 =
    let foo: Foo1277 = Foo1277.Foo Foo1276.foo
