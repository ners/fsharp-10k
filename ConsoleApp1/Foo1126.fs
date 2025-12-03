namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1126 = Foo of Foo1125 | Bar

[<RequireQualifiedAccess>]
module Foo1126 =
    let foo: Foo1126 = Foo1126.Foo Foo1125.foo
