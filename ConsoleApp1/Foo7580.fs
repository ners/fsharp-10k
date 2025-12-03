namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7580 = Foo of Foo7579 | Bar

[<RequireQualifiedAccess>]
module Foo7580 =
    let foo: Foo7580 = Foo7580.Foo Foo7579.foo
