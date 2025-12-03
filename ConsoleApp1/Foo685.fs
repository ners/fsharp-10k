namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo685 = Foo of Foo684 | Bar

[<RequireQualifiedAccess>]
module Foo685 =
    let foo: Foo685 = Foo685.Foo Foo684.foo
