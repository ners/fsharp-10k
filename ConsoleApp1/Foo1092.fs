namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1092 = Foo of Foo1091 | Bar

[<RequireQualifiedAccess>]
module Foo1092 =
    let foo: Foo1092 = Foo1092.Foo Foo1091.foo
