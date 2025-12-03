namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7385 = Foo of Foo7384 | Bar

[<RequireQualifiedAccess>]
module Foo7385 =
    let foo: Foo7385 = Foo7385.Foo Foo7384.foo
