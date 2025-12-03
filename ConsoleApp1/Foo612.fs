namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo612 = Foo of Foo611 | Bar

[<RequireQualifiedAccess>]
module Foo612 =
    let foo: Foo612 = Foo612.Foo Foo611.foo
