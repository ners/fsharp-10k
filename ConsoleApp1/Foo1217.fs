namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1217 = Foo of Foo1216 | Bar

[<RequireQualifiedAccess>]
module Foo1217 =
    let foo: Foo1217 = Foo1217.Foo Foo1216.foo
