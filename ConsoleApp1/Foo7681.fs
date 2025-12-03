namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7681 = Foo of Foo7680 | Bar

[<RequireQualifiedAccess>]
module Foo7681 =
    let foo: Foo7681 = Foo7681.Foo Foo7680.foo
