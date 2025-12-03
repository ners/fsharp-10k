namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7851 = Foo of Foo7850 | Bar

[<RequireQualifiedAccess>]
module Foo7851 =
    let foo: Foo7851 = Foo7851.Foo Foo7850.foo
