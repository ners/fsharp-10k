namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1208 = Foo of Foo1207 | Bar

[<RequireQualifiedAccess>]
module Foo1208 =
    let foo: Foo1208 = Foo1208.Foo Foo1207.foo
