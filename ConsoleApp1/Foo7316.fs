namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7316 = Foo of Foo7315 | Bar

[<RequireQualifiedAccess>]
module Foo7316 =
    let foo: Foo7316 = Foo7316.Foo Foo7315.foo
