namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7923 = Foo of Foo7922 | Bar

[<RequireQualifiedAccess>]
module Foo7923 =
    let foo: Foo7923 = Foo7923.Foo Foo7922.foo
