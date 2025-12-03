namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9490 = Foo of Foo9489 | Bar

[<RequireQualifiedAccess>]
module Foo9490 =
    let foo: Foo9490 = Foo9490.Foo Foo9489.foo
