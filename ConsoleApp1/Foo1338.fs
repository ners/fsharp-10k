namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1338 = Foo of Foo1337 | Bar

[<RequireQualifiedAccess>]
module Foo1338 =
    let foo: Foo1338 = Foo1338.Foo Foo1337.foo
