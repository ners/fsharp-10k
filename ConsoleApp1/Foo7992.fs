namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7992 = Foo of Foo7991 | Bar

[<RequireQualifiedAccess>]
module Foo7992 =
    let foo: Foo7992 = Foo7992.Foo Foo7991.foo
