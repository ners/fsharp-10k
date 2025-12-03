namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7876 = Foo of Foo7875 | Bar

[<RequireQualifiedAccess>]
module Foo7876 =
    let foo: Foo7876 = Foo7876.Foo Foo7875.foo
