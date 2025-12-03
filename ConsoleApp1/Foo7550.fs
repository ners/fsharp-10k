namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7550 = Foo of Foo7549 | Bar

[<RequireQualifiedAccess>]
module Foo7550 =
    let foo: Foo7550 = Foo7550.Foo Foo7549.foo
