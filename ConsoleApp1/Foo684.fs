namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo684 = Foo of Foo683 | Bar

[<RequireQualifiedAccess>]
module Foo684 =
    let foo: Foo684 = Foo684.Foo Foo683.foo
