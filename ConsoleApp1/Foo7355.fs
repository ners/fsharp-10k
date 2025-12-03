namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7355 = Foo of Foo7354 | Bar

[<RequireQualifiedAccess>]
module Foo7355 =
    let foo: Foo7355 = Foo7355.Foo Foo7354.foo
