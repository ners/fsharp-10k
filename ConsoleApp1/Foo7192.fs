namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7192 = Foo of Foo7191 | Bar

[<RequireQualifiedAccess>]
module Foo7192 =
    let foo: Foo7192 = Foo7192.Foo Foo7191.foo
