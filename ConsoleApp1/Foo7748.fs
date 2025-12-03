namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7748 = Foo of Foo7747 | Bar

[<RequireQualifiedAccess>]
module Foo7748 =
    let foo: Foo7748 = Foo7748.Foo Foo7747.foo
