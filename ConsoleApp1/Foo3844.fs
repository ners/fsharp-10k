namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3844 = Foo of Foo3843 | Bar

[<RequireQualifiedAccess>]
module Foo3844 =
    let foo: Foo3844 = Foo3844.Foo Foo3843.foo
