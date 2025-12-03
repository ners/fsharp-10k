namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo927 = Foo of Foo926 | Bar

[<RequireQualifiedAccess>]
module Foo927 =
    let foo: Foo927 = Foo927.Foo Foo926.foo
