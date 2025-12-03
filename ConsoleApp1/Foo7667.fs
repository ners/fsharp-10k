namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7667 = Foo of Foo7666 | Bar

[<RequireQualifiedAccess>]
module Foo7667 =
    let foo: Foo7667 = Foo7667.Foo Foo7666.foo
