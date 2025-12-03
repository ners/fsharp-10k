namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7551 = Foo of Foo7550 | Bar

[<RequireQualifiedAccess>]
module Foo7551 =
    let foo: Foo7551 = Foo7551.Foo Foo7550.foo
