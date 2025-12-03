namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3843 = Foo of Foo3842 | Bar

[<RequireQualifiedAccess>]
module Foo3843 =
    let foo: Foo3843 = Foo3843.Foo Foo3842.foo
