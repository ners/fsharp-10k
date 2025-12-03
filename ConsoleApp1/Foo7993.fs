namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7993 = Foo of Foo7992 | Bar

[<RequireQualifiedAccess>]
module Foo7993 =
    let foo: Foo7993 = Foo7993.Foo Foo7992.foo
