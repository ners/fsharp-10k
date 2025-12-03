namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo132 = Foo of Foo131 | Bar

[<RequireQualifiedAccess>]
module Foo132 =
    let foo: Foo132 = Foo132.Foo Foo131.foo
