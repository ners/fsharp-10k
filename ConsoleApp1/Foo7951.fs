namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7951 = Foo of Foo7950 | Bar

[<RequireQualifiedAccess>]
module Foo7951 =
    let foo: Foo7951 = Foo7951.Foo Foo7950.foo
