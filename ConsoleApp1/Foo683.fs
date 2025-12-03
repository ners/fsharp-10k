namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo683 = Foo of Foo682 | Bar

[<RequireQualifiedAccess>]
module Foo683 =
    let foo: Foo683 = Foo683.Foo Foo682.foo
