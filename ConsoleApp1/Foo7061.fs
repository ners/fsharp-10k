namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7061 = Foo of Foo7060 | Bar

[<RequireQualifiedAccess>]
module Foo7061 =
    let foo: Foo7061 = Foo7061.Foo Foo7060.foo
