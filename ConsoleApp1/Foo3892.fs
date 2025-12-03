namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3892 = Foo of Foo3891 | Bar

[<RequireQualifiedAccess>]
module Foo3892 =
    let foo: Foo3892 = Foo3892.Foo Foo3891.foo
