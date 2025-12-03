namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3860 = Foo of Foo3859 | Bar

[<RequireQualifiedAccess>]
module Foo3860 =
    let foo: Foo3860 = Foo3860.Foo Foo3859.foo
