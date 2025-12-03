namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7186 = Foo of Foo7185 | Bar

[<RequireQualifiedAccess>]
module Foo7186 =
    let foo: Foo7186 = Foo7186.Foo Foo7185.foo
