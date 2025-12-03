namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7070 = Foo of Foo7069 | Bar

[<RequireQualifiedAccess>]
module Foo7070 =
    let foo: Foo7070 = Foo7070.Foo Foo7069.foo
