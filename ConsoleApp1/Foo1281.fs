namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1281 = Foo of Foo1280 | Bar

[<RequireQualifiedAccess>]
module Foo1281 =
    let foo: Foo1281 = Foo1281.Foo Foo1280.foo
