namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1315 = Foo of Foo1314 | Bar

[<RequireQualifiedAccess>]
module Foo1315 =
    let foo: Foo1315 = Foo1315.Foo Foo1314.foo
