namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7324 = Foo of Foo7323 | Bar

[<RequireQualifiedAccess>]
module Foo7324 =
    let foo: Foo7324 = Foo7324.Foo Foo7323.foo
