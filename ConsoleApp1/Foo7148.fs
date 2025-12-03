namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7148 = Foo of Foo7147 | Bar

[<RequireQualifiedAccess>]
module Foo7148 =
    let foo: Foo7148 = Foo7148.Foo Foo7147.foo
