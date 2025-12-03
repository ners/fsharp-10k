namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3963 = Foo of Foo3962 | Bar

[<RequireQualifiedAccess>]
module Foo3963 =
    let foo: Foo3963 = Foo3963.Foo Foo3962.foo
