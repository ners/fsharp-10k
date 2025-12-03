namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7478 = Foo of Foo7477 | Bar

[<RequireQualifiedAccess>]
module Foo7478 =
    let foo: Foo7478 = Foo7478.Foo Foo7477.foo
