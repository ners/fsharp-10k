namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3201 = Foo of Foo3200 | Bar

[<RequireQualifiedAccess>]
module Foo3201 =
    let foo: Foo3201 = Foo3201.Foo Foo3200.foo
