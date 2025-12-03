namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7899 = Foo of Foo7898 | Bar

[<RequireQualifiedAccess>]
module Foo7899 =
    let foo: Foo7899 = Foo7899.Foo Foo7898.foo
