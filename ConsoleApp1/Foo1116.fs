namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1116 = Foo of Foo1115 | Bar

[<RequireQualifiedAccess>]
module Foo1116 =
    let foo: Foo1116 = Foo1116.Foo Foo1115.foo
