namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1240 = Foo of Foo1239 | Bar

[<RequireQualifiedAccess>]
module Foo1240 =
    let foo: Foo1240 = Foo1240.Foo Foo1239.foo
