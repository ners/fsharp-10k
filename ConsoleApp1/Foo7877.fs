namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7877 = Foo of Foo7876 | Bar

[<RequireQualifiedAccess>]
module Foo7877 =
    let foo: Foo7877 = Foo7877.Foo Foo7876.foo
