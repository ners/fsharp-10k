namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1271 = Foo of Foo1270 | Bar

[<RequireQualifiedAccess>]
module Foo1271 =
    let foo: Foo1271 = Foo1271.Foo Foo1270.foo
