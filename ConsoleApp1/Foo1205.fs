namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1205 = Foo of Foo1204 | Bar

[<RequireQualifiedAccess>]
module Foo1205 =
    let foo: Foo1205 = Foo1205.Foo Foo1204.foo
