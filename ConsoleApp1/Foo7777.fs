namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7777 = Foo of Foo7776 | Bar

[<RequireQualifiedAccess>]
module Foo7777 =
    let foo: Foo7777 = Foo7777.Foo Foo7776.foo
