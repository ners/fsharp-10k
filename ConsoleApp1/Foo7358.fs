namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7358 = Foo of Foo7357 | Bar

[<RequireQualifiedAccess>]
module Foo7358 =
    let foo: Foo7358 = Foo7358.Foo Foo7357.foo
