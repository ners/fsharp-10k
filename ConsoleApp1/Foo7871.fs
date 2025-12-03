namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7871 = Foo of Foo7870 | Bar

[<RequireQualifiedAccess>]
module Foo7871 =
    let foo: Foo7871 = Foo7871.Foo Foo7870.foo
