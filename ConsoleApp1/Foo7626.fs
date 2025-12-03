namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7626 = Foo of Foo7625 | Bar

[<RequireQualifiedAccess>]
module Foo7626 =
    let foo: Foo7626 = Foo7626.Foo Foo7625.foo
