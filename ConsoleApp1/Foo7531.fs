namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7531 = Foo of Foo7530 | Bar

[<RequireQualifiedAccess>]
module Foo7531 =
    let foo: Foo7531 = Foo7531.Foo Foo7530.foo
