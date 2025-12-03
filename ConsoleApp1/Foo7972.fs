namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7972 = Foo of Foo7971 | Bar

[<RequireQualifiedAccess>]
module Foo7972 =
    let foo: Foo7972 = Foo7972.Foo Foo7971.foo
