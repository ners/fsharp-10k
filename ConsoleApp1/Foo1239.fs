namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1239 = Foo of Foo1238 | Bar

[<RequireQualifiedAccess>]
module Foo1239 =
    let foo: Foo1239 = Foo1239.Foo Foo1238.foo
