namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1376 = Foo of Foo1375 | Bar

[<RequireQualifiedAccess>]
module Foo1376 =
    let foo: Foo1376 = Foo1376.Foo Foo1375.foo
