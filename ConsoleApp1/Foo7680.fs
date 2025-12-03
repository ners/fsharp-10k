namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7680 = Foo of Foo7679 | Bar

[<RequireQualifiedAccess>]
module Foo7680 =
    let foo: Foo7680 = Foo7680.Foo Foo7679.foo
