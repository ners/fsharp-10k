namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7554 = Foo of Foo7553 | Bar

[<RequireQualifiedAccess>]
module Foo7554 =
    let foo: Foo7554 = Foo7554.Foo Foo7553.foo
