namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7296 = Foo of Foo7295 | Bar

[<RequireQualifiedAccess>]
module Foo7296 =
    let foo: Foo7296 = Foo7296.Foo Foo7295.foo
