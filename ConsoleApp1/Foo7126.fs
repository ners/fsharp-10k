namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7126 = Foo of Foo7125 | Bar

[<RequireQualifiedAccess>]
module Foo7126 =
    let foo: Foo7126 = Foo7126.Foo Foo7125.foo
