namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7118 = Foo of Foo7117 | Bar

[<RequireQualifiedAccess>]
module Foo7118 =
    let foo: Foo7118 = Foo7118.Foo Foo7117.foo
