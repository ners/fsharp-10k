namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1209 = Foo of Foo1208 | Bar

[<RequireQualifiedAccess>]
module Foo1209 =
    let foo: Foo1209 = Foo1209.Foo Foo1208.foo
