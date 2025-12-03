namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7024 = Foo of Foo7023 | Bar

[<RequireQualifiedAccess>]
module Foo7024 =
    let foo: Foo7024 = Foo7024.Foo Foo7023.foo
