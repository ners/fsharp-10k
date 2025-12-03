namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1309 = Foo of Foo1308 | Bar

[<RequireQualifiedAccess>]
module Foo1309 =
    let foo: Foo1309 = Foo1309.Foo Foo1308.foo
