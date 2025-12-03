namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7575 = Foo of Foo7574 | Bar

[<RequireQualifiedAccess>]
module Foo7575 =
    let foo: Foo7575 = Foo7575.Foo Foo7574.foo
