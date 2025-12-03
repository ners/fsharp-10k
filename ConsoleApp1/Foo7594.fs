namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7594 = Foo of Foo7593 | Bar

[<RequireQualifiedAccess>]
module Foo7594 =
    let foo: Foo7594 = Foo7594.Foo Foo7593.foo
