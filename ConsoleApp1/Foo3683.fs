namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3683 = Foo of Foo3682 | Bar

[<RequireQualifiedAccess>]
module Foo3683 =
    let foo: Foo3683 = Foo3683.Foo Foo3682.foo
