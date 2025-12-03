namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7388 = Foo of Foo7387 | Bar

[<RequireQualifiedAccess>]
module Foo7388 =
    let foo: Foo7388 = Foo7388.Foo Foo7387.foo
