namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7425 = Foo of Foo7424 | Bar

[<RequireQualifiedAccess>]
module Foo7425 =
    let foo: Foo7425 = Foo7425.Foo Foo7424.foo
