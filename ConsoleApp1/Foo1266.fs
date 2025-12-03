namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1266 = Foo of Foo1265 | Bar

[<RequireQualifiedAccess>]
module Foo1266 =
    let foo: Foo1266 = Foo1266.Foo Foo1265.foo
