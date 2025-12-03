namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo641 = Foo of Foo640 | Bar

[<RequireQualifiedAccess>]
module Foo641 =
    let foo: Foo641 = Foo641.Foo Foo640.foo
