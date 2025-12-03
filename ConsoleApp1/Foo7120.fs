namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7120 = Foo of Foo7119 | Bar

[<RequireQualifiedAccess>]
module Foo7120 =
    let foo: Foo7120 = Foo7120.Foo Foo7119.foo
