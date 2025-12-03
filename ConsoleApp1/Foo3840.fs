namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3840 = Foo of Foo3839 | Bar

[<RequireQualifiedAccess>]
module Foo3840 =
    let foo: Foo3840 = Foo3840.Foo Foo3839.foo
