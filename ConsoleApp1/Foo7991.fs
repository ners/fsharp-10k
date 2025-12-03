namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7991 = Foo of Foo7990 | Bar

[<RequireQualifiedAccess>]
module Foo7991 =
    let foo: Foo7991 = Foo7991.Foo Foo7990.foo
