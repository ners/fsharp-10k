namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3927 = Foo of Foo3926 | Bar

[<RequireQualifiedAccess>]
module Foo3927 =
    let foo: Foo3927 = Foo3927.Foo Foo3926.foo
