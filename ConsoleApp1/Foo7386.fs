namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7386 = Foo of Foo7385 | Bar

[<RequireQualifiedAccess>]
module Foo7386 =
    let foo: Foo7386 = Foo7386.Foo Foo7385.foo
