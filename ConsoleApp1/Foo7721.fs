namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7721 = Foo of Foo7720 | Bar

[<RequireQualifiedAccess>]
module Foo7721 =
    let foo: Foo7721 = Foo7721.Foo Foo7720.foo
