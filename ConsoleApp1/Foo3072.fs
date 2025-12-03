namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3072 = Foo of Foo3071 | Bar

[<RequireQualifiedAccess>]
module Foo3072 =
    let foo: Foo3072 = Foo3072.Foo Foo3071.foo
