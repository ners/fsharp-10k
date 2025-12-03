namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7455 = Foo of Foo7454 | Bar

[<RequireQualifiedAccess>]
module Foo7455 =
    let foo: Foo7455 = Foo7455.Foo Foo7454.foo
