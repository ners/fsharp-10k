namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7119 = Foo of Foo7118 | Bar

[<RequireQualifiedAccess>]
module Foo7119 =
    let foo: Foo7119 = Foo7119.Foo Foo7118.foo
