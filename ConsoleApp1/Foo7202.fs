namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7202 = Foo of Foo7201 | Bar

[<RequireQualifiedAccess>]
module Foo7202 =
    let foo: Foo7202 = Foo7202.Foo Foo7201.foo
