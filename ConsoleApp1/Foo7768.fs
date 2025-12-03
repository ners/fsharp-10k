namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7768 = Foo of Foo7767 | Bar

[<RequireQualifiedAccess>]
module Foo7768 =
    let foo: Foo7768 = Foo7768.Foo Foo7767.foo
