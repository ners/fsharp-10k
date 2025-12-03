namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3862 = Foo of Foo3861 | Bar

[<RequireQualifiedAccess>]
module Foo3862 =
    let foo: Foo3862 = Foo3862.Foo Foo3861.foo
