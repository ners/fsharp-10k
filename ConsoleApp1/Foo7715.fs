namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7715 = Foo of Foo7714 | Bar

[<RequireQualifiedAccess>]
module Foo7715 =
    let foo: Foo7715 = Foo7715.Foo Foo7714.foo
