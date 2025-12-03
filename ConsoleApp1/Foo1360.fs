namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1360 = Foo of Foo1359 | Bar

[<RequireQualifiedAccess>]
module Foo1360 =
    let foo: Foo1360 = Foo1360.Foo Foo1359.foo
