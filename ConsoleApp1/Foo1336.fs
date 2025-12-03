namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1336 = Foo of Foo1335 | Bar

[<RequireQualifiedAccess>]
module Foo1336 =
    let foo: Foo1336 = Foo1336.Foo Foo1335.foo
