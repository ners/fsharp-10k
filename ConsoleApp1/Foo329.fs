namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo329 = Foo of Foo328 | Bar

[<RequireQualifiedAccess>]
module Foo329 =
    let foo: Foo329 = Foo329.Foo Foo328.foo
