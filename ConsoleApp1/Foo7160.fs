namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7160 = Foo of Foo7159 | Bar

[<RequireQualifiedAccess>]
module Foo7160 =
    let foo: Foo7160 = Foo7160.Foo Foo7159.foo
