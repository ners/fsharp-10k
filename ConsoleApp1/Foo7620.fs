namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7620 = Foo of Foo7619 | Bar

[<RequireQualifiedAccess>]
module Foo7620 =
    let foo: Foo7620 = Foo7620.Foo Foo7619.foo
