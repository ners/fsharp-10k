namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7147 = Foo of Foo7146 | Bar

[<RequireQualifiedAccess>]
module Foo7147 =
    let foo: Foo7147 = Foo7147.Foo Foo7146.foo
