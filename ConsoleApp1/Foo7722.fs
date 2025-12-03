namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7722 = Foo of Foo7721 | Bar

[<RequireQualifiedAccess>]
module Foo7722 =
    let foo: Foo7722 = Foo7722.Foo Foo7721.foo
