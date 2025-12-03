namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7579 = Foo of Foo7578 | Bar

[<RequireQualifiedAccess>]
module Foo7579 =
    let foo: Foo7579 = Foo7579.Foo Foo7578.foo
