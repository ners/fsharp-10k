namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7096 = Foo of Foo7095 | Bar

[<RequireQualifiedAccess>]
module Foo7096 =
    let foo: Foo7096 = Foo7096.Foo Foo7095.foo
