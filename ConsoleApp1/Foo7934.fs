namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7934 = Foo of Foo7933 | Bar

[<RequireQualifiedAccess>]
module Foo7934 =
    let foo: Foo7934 = Foo7934.Foo Foo7933.foo
