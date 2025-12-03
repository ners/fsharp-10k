namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7225 = Foo of Foo7224 | Bar

[<RequireQualifiedAccess>]
module Foo7225 =
    let foo: Foo7225 = Foo7225.Foo Foo7224.foo
