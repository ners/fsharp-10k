namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7194 = Foo of Foo7193 | Bar

[<RequireQualifiedAccess>]
module Foo7194 =
    let foo: Foo7194 = Foo7194.Foo Foo7193.foo
