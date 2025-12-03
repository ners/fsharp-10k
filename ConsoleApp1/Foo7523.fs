namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7523 = Foo of Foo7522 | Bar

[<RequireQualifiedAccess>]
module Foo7523 =
    let foo: Foo7523 = Foo7523.Foo Foo7522.foo
