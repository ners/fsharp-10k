namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo736 = Foo of Foo735 | Bar

[<RequireQualifiedAccess>]
module Foo736 =
    let foo: Foo736 = Foo736.Foo Foo735.foo
