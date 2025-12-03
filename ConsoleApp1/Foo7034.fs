namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7034 = Foo of Foo7033 | Bar

[<RequireQualifiedAccess>]
module Foo7034 =
    let foo: Foo7034 = Foo7034.Foo Foo7033.foo
