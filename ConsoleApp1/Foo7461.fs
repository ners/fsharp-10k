namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7461 = Foo of Foo7460 | Bar

[<RequireQualifiedAccess>]
module Foo7461 =
    let foo: Foo7461 = Foo7461.Foo Foo7460.foo
