namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo446 = Foo of Foo445 | Bar

[<RequireQualifiedAccess>]
module Foo446 =
    let foo: Foo446 = Foo446.Foo Foo445.foo
