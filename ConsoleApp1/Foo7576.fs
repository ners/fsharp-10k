namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7576 = Foo of Foo7575 | Bar

[<RequireQualifiedAccess>]
module Foo7576 =
    let foo: Foo7576 = Foo7576.Foo Foo7575.foo
