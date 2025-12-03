namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7760 = Foo of Foo7759 | Bar

[<RequireQualifiedAccess>]
module Foo7760 =
    let foo: Foo7760 = Foo7760.Foo Foo7759.foo
