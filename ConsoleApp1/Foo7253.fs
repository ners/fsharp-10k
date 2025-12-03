namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7253 = Foo of Foo7252 | Bar

[<RequireQualifiedAccess>]
module Foo7253 =
    let foo: Foo7253 = Foo7253.Foo Foo7252.foo
