namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3739 = Foo of Foo3738 | Bar

[<RequireQualifiedAccess>]
module Foo3739 =
    let foo: Foo3739 = Foo3739.Foo Foo3738.foo
