namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7466 = Foo of Foo7465 | Bar

[<RequireQualifiedAccess>]
module Foo7466 =
    let foo: Foo7466 = Foo7466.Foo Foo7465.foo
