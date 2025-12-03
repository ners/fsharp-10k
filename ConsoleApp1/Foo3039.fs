namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3039 = Foo of Foo3038 | Bar

[<RequireQualifiedAccess>]
module Foo3039 =
    let foo: Foo3039 = Foo3039.Foo Foo3038.foo
