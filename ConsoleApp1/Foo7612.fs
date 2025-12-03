namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7612 = Foo of Foo7611 | Bar

[<RequireQualifiedAccess>]
module Foo7612 =
    let foo: Foo7612 = Foo7612.Foo Foo7611.foo
