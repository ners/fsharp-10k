namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7456 = Foo of Foo7455 | Bar

[<RequireQualifiedAccess>]
module Foo7456 =
    let foo: Foo7456 = Foo7456.Foo Foo7455.foo
