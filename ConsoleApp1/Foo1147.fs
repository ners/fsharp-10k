namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1147 = Foo of Foo1146 | Bar

[<RequireQualifiedAccess>]
module Foo1147 =
    let foo: Foo1147 = Foo1147.Foo Foo1146.foo
