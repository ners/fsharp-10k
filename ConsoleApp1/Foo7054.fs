namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7054 = Foo of Foo7053 | Bar

[<RequireQualifiedAccess>]
module Foo7054 =
    let foo: Foo7054 = Foo7054.Foo Foo7053.foo
