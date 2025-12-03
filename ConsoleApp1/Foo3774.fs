namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3774 = Foo of Foo3773 | Bar

[<RequireQualifiedAccess>]
module Foo3774 =
    let foo: Foo3774 = Foo3774.Foo Foo3773.foo
