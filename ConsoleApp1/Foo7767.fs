namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7767 = Foo of Foo7766 | Bar

[<RequireQualifiedAccess>]
module Foo7767 =
    let foo: Foo7767 = Foo7767.Foo Foo7766.foo
