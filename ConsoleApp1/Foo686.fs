namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo686 = Foo of Foo685 | Bar

[<RequireQualifiedAccess>]
module Foo686 =
    let foo: Foo686 = Foo686.Foo Foo685.foo
