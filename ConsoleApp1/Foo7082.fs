namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7082 = Foo of Foo7081 | Bar

[<RequireQualifiedAccess>]
module Foo7082 =
    let foo: Foo7082 = Foo7082.Foo Foo7081.foo
