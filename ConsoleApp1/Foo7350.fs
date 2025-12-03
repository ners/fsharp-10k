namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7350 = Foo of Foo7349 | Bar

[<RequireQualifiedAccess>]
module Foo7350 =
    let foo: Foo7350 = Foo7350.Foo Foo7349.foo
