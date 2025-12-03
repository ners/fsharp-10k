namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7325 = Foo of Foo7324 | Bar

[<RequireQualifiedAccess>]
module Foo7325 =
    let foo: Foo7325 = Foo7325.Foo Foo7324.foo
