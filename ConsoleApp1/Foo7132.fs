namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7132 = Foo of Foo7131 | Bar

[<RequireQualifiedAccess>]
module Foo7132 =
    let foo: Foo7132 = Foo7132.Foo Foo7131.foo
