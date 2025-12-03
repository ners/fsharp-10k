namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1363 = Foo of Foo1362 | Bar

[<RequireQualifiedAccess>]
module Foo1363 =
    let foo: Foo1363 = Foo1363.Foo Foo1362.foo
