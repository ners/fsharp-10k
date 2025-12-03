namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo445 = Foo of Foo444 | Bar

[<RequireQualifiedAccess>]
module Foo445 =
    let foo: Foo445 = Foo445.Foo Foo444.foo
