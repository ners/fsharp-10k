namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7700 = Foo of Foo7699 | Bar

[<RequireQualifiedAccess>]
module Foo7700 =
    let foo: Foo7700 = Foo7700.Foo Foo7699.foo
