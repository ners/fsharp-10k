namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3453 = Foo of Foo3452 | Bar

[<RequireQualifiedAccess>]
module Foo3453 =
    let foo: Foo3453 = Foo3453.Foo Foo3452.foo
