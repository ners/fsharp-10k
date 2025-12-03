namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1272 = Foo of Foo1271 | Bar

[<RequireQualifiedAccess>]
module Foo1272 =
    let foo: Foo1272 = Foo1272.Foo Foo1271.foo
