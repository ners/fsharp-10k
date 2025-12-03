namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8714 = Foo of Foo8713 | Bar

[<RequireQualifiedAccess>]
module Foo8714 =
    let foo: Foo8714 = Foo8714.Foo Foo8713.foo
