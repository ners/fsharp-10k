namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7955 = Foo of Foo7954 | Bar

[<RequireQualifiedAccess>]
module Foo7955 =
    let foo: Foo7955 = Foo7955.Foo Foo7954.foo
