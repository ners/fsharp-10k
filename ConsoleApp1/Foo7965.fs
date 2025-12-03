namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7965 = Foo of Foo7964 | Bar

[<RequireQualifiedAccess>]
module Foo7965 =
    let foo: Foo7965 = Foo7965.Foo Foo7964.foo
