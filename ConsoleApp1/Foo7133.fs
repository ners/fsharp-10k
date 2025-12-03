namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7133 = Foo of Foo7132 | Bar

[<RequireQualifiedAccess>]
module Foo7133 =
    let foo: Foo7133 = Foo7133.Foo Foo7132.foo
