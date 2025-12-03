namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7084 = Foo of Foo7083 | Bar

[<RequireQualifiedAccess>]
module Foo7084 =
    let foo: Foo7084 = Foo7084.Foo Foo7083.foo
