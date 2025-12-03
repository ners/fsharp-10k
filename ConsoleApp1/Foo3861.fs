namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3861 = Foo of Foo3860 | Bar

[<RequireQualifiedAccess>]
module Foo3861 =
    let foo: Foo3861 = Foo3861.Foo Foo3860.foo
