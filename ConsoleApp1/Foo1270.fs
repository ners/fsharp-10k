namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1270 = Foo of Foo1269 | Bar

[<RequireQualifiedAccess>]
module Foo1270 =
    let foo: Foo1270 = Foo1270.Foo Foo1269.foo
