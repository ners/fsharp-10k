namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7977 = Foo of Foo7976 | Bar

[<RequireQualifiedAccess>]
module Foo7977 =
    let foo: Foo7977 = Foo7977.Foo Foo7976.foo
