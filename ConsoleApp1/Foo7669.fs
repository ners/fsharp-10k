namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7669 = Foo of Foo7668 | Bar

[<RequireQualifiedAccess>]
module Foo7669 =
    let foo: Foo7669 = Foo7669.Foo Foo7668.foo
