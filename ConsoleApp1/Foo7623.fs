namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7623 = Foo of Foo7622 | Bar

[<RequireQualifiedAccess>]
module Foo7623 =
    let foo: Foo7623 = Foo7623.Foo Foo7622.foo
