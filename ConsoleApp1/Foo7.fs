namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7 = Foo of Foo6 | Bar

[<RequireQualifiedAccess>]
module Foo7 =
    let foo: Foo7 = Foo7.Foo Foo6.foo
