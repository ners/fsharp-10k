namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1337 = Foo of Foo1336 | Bar

[<RequireQualifiedAccess>]
module Foo1337 =
    let foo: Foo1337 = Foo1337.Foo Foo1336.foo
