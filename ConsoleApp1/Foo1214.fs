namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1214 = Foo of Foo1213 | Bar

[<RequireQualifiedAccess>]
module Foo1214 =
    let foo: Foo1214 = Foo1214.Foo Foo1213.foo
