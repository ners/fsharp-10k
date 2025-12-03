namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7230 = Foo of Foo7229 | Bar

[<RequireQualifiedAccess>]
module Foo7230 =
    let foo: Foo7230 = Foo7230.Foo Foo7229.foo
