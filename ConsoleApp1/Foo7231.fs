namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7231 = Foo of Foo7230 | Bar

[<RequireQualifiedAccess>]
module Foo7231 =
    let foo: Foo7231 = Foo7231.Foo Foo7230.foo
