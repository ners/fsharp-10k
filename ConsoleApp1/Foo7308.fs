namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7308 = Foo of Foo7307 | Bar

[<RequireQualifiedAccess>]
module Foo7308 =
    let foo: Foo7308 = Foo7308.Foo Foo7307.foo
