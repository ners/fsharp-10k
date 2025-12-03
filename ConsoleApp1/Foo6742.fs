namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6742 = Foo of Foo6741 | Bar

[<RequireQualifiedAccess>]
module Foo6742 =
    let foo: Foo6742 = Foo6742.Foo Foo6741.foo
