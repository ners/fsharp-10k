namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo737 = Foo of Foo736 | Bar

[<RequireQualifiedAccess>]
module Foo737 =
    let foo: Foo737 = Foo737.Foo Foo736.foo
