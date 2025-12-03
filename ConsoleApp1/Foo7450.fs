namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7450 = Foo of Foo7449 | Bar

[<RequireQualifiedAccess>]
module Foo7450 =
    let foo: Foo7450 = Foo7450.Foo Foo7449.foo
