namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7668 = Foo of Foo7667 | Bar

[<RequireQualifiedAccess>]
module Foo7668 =
    let foo: Foo7668 = Foo7668.Foo Foo7667.foo
