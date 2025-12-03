namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7958 = Foo of Foo7957 | Bar

[<RequireQualifiedAccess>]
module Foo7958 =
    let foo: Foo7958 = Foo7958.Foo Foo7957.foo
