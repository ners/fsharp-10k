namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6743 = Foo of Foo6742 | Bar

[<RequireQualifiedAccess>]
module Foo6743 =
    let foo: Foo6743 = Foo6743.Foo Foo6742.foo
