namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7451 = Foo of Foo7450 | Bar

[<RequireQualifiedAccess>]
module Foo7451 =
    let foo: Foo7451 = Foo7451.Foo Foo7450.foo
