namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7816 = Foo of Foo7815 | Bar

[<RequireQualifiedAccess>]
module Foo7816 =
    let foo: Foo7816 = Foo7816.Foo Foo7815.foo
