namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3742 = Foo of Foo3741 | Bar

[<RequireQualifiedAccess>]
module Foo3742 =
    let foo: Foo3742 = Foo3742.Foo Foo3741.foo
