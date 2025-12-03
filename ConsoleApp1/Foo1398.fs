namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1398 = Foo of Foo1397 | Bar

[<RequireQualifiedAccess>]
module Foo1398 =
    let foo: Foo1398 = Foo1398.Foo Foo1397.foo
