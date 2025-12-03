namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7905 = Foo of Foo7904 | Bar

[<RequireQualifiedAccess>]
module Foo7905 =
    let foo: Foo7905 = Foo7905.Foo Foo7904.foo
