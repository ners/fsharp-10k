namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7050 = Foo of Foo7049 | Bar

[<RequireQualifiedAccess>]
module Foo7050 =
    let foo: Foo7050 = Foo7050.Foo Foo7049.foo
