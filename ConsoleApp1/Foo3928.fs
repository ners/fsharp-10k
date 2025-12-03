namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3928 = Foo of Foo3927 | Bar

[<RequireQualifiedAccess>]
module Foo3928 =
    let foo: Foo3928 = Foo3928.Foo Foo3927.foo
