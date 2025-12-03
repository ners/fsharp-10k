namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3788 = Foo of Foo3787 | Bar

[<RequireQualifiedAccess>]
module Foo3788 =
    let foo: Foo3788 = Foo3788.Foo Foo3787.foo
