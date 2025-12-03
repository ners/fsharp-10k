namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7375 = Foo of Foo7374 | Bar

[<RequireQualifiedAccess>]
module Foo7375 =
    let foo: Foo7375 = Foo7375.Foo Foo7374.foo
