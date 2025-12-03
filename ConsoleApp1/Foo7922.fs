namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7922 = Foo of Foo7921 | Bar

[<RequireQualifiedAccess>]
module Foo7922 =
    let foo: Foo7922 = Foo7922.Foo Foo7921.foo
