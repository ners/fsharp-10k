namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1310 = Foo of Foo1309 | Bar

[<RequireQualifiedAccess>]
module Foo1310 =
    let foo: Foo1310 = Foo1310.Foo Foo1309.foo
