namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3454 = Foo of Foo3453 | Bar

[<RequireQualifiedAccess>]
module Foo3454 =
    let foo: Foo3454 = Foo3454.Foo Foo3453.foo
