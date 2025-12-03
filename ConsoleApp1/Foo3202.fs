namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3202 = Foo of Foo3201 | Bar

[<RequireQualifiedAccess>]
module Foo3202 =
    let foo: Foo3202 = Foo3202.Foo Foo3201.foo
