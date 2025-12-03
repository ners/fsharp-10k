namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5810 = Foo of Foo5809 | Bar

[<RequireQualifiedAccess>]
module Foo5810 =
    let foo: Foo5810 = Foo5810.Foo Foo5809.foo
