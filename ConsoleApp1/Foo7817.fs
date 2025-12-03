namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7817 = Foo of Foo7816 | Bar

[<RequireQualifiedAccess>]
module Foo7817 =
    let foo: Foo7817 = Foo7817.Foo Foo7816.foo
