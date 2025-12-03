namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7995 = Foo of Foo7994 | Bar

[<RequireQualifiedAccess>]
module Foo7995 =
    let foo: Foo7995 = Foo7995.Foo Foo7994.foo
