namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7606 = Foo of Foo7605 | Bar

[<RequireQualifiedAccess>]
module Foo7606 =
    let foo: Foo7606 = Foo7606.Foo Foo7605.foo
