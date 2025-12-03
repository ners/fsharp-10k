namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1444 = Foo of Foo1443 | Bar

[<RequireQualifiedAccess>]
module Foo1444 =
    let foo: Foo1444 = Foo1444.Foo Foo1443.foo
