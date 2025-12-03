namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7898 = Foo of Foo7897 | Bar

[<RequireQualifiedAccess>]
module Foo7898 =
    let foo: Foo7898 = Foo7898.Foo Foo7897.foo
