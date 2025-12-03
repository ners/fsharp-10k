namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7081 = Foo of Foo7080 | Bar

[<RequireQualifiedAccess>]
module Foo7081 =
    let foo: Foo7081 = Foo7081.Foo Foo7080.foo
