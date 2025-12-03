namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7378 = Foo of Foo7377 | Bar

[<RequireQualifiedAccess>]
module Foo7378 =
    let foo: Foo7378 = Foo7378.Foo Foo7377.foo
