namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7402 = Foo of Foo7401 | Bar

[<RequireQualifiedAccess>]
module Foo7402 =
    let foo: Foo7402 = Foo7402.Foo Foo7401.foo
