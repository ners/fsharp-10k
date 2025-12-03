namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7570 = Foo of Foo7569 | Bar

[<RequireQualifiedAccess>]
module Foo7570 =
    let foo: Foo7570 = Foo7570.Foo Foo7569.foo
