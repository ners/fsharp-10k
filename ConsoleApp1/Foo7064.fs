namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7064 = Foo of Foo7063 | Bar

[<RequireQualifiedAccess>]
module Foo7064 =
    let foo: Foo7064 = Foo7064.Foo Foo7063.foo
