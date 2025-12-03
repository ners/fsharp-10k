namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1292 = Foo of Foo1291 | Bar

[<RequireQualifiedAccess>]
module Foo1292 =
    let foo: Foo1292 = Foo1292.Foo Foo1291.foo
