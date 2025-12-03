namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7206 = Foo of Foo7205 | Bar

[<RequireQualifiedAccess>]
module Foo7206 =
    let foo: Foo7206 = Foo7206.Foo Foo7205.foo
