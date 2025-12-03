namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7071 = Foo of Foo7070 | Bar

[<RequireQualifiedAccess>]
module Foo7071 =
    let foo: Foo7071 = Foo7071.Foo Foo7070.foo
