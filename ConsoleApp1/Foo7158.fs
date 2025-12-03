namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7158 = Foo of Foo7157 | Bar

[<RequireQualifiedAccess>]
module Foo7158 =
    let foo: Foo7158 = Foo7158.Foo Foo7157.foo
