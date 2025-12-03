namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7482 = Foo of Foo7481 | Bar

[<RequireQualifiedAccess>]
module Foo7482 =
    let foo: Foo7482 = Foo7482.Foo Foo7481.foo
