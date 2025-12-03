namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7159 = Foo of Foo7158 | Bar

[<RequireQualifiedAccess>]
module Foo7159 =
    let foo: Foo7159 = Foo7159.Foo Foo7158.foo
