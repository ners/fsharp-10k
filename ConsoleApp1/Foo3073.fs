namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3073 = Foo of Foo3072 | Bar

[<RequireQualifiedAccess>]
module Foo3073 =
    let foo: Foo3073 = Foo3073.Foo Foo3072.foo
