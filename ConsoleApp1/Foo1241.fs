namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1241 = Foo of Foo1240 | Bar

[<RequireQualifiedAccess>]
module Foo1241 =
    let foo: Foo1241 = Foo1241.Foo Foo1240.foo
