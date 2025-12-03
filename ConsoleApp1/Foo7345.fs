namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7345 = Foo of Foo7344 | Bar

[<RequireQualifiedAccess>]
module Foo7345 =
    let foo: Foo7345 = Foo7345.Foo Foo7344.foo
