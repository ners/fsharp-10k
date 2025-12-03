namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7501 = Foo of Foo7500 | Bar

[<RequireQualifiedAccess>]
module Foo7501 =
    let foo: Foo7501 = Foo7501.Foo Foo7500.foo
