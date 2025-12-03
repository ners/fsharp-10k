namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7761 = Foo of Foo7760 | Bar

[<RequireQualifiedAccess>]
module Foo7761 =
    let foo: Foo7761 = Foo7761.Foo Foo7760.foo
