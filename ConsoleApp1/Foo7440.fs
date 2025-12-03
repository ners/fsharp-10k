namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7440 = Foo of Foo7439 | Bar

[<RequireQualifiedAccess>]
module Foo7440 =
    let foo: Foo7440 = Foo7440.Foo Foo7439.foo
