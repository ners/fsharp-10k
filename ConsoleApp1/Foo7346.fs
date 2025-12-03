namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7346 = Foo of Foo7345 | Bar

[<RequireQualifiedAccess>]
module Foo7346 =
    let foo: Foo7346 = Foo7346.Foo Foo7345.foo
