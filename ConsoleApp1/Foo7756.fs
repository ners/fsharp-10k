namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7756 = Foo of Foo7755 | Bar

[<RequireQualifiedAccess>]
module Foo7756 =
    let foo: Foo7756 = Foo7756.Foo Foo7755.foo
