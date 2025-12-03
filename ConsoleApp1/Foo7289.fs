namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7289 = Foo of Foo7288 | Bar

[<RequireQualifiedAccess>]
module Foo7289 =
    let foo: Foo7289 = Foo7289.Foo Foo7288.foo
