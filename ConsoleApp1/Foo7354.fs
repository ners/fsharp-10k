namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7354 = Foo of Foo7353 | Bar

[<RequireQualifiedAccess>]
module Foo7354 =
    let foo: Foo7354 = Foo7354.Foo Foo7353.foo
