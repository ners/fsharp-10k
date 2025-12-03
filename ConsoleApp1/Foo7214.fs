namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7214 = Foo of Foo7213 | Bar

[<RequireQualifiedAccess>]
module Foo7214 =
    let foo: Foo7214 = Foo7214.Foo Foo7213.foo
