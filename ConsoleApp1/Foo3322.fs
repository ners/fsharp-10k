namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3322 = Foo of Foo3321 | Bar

[<RequireQualifiedAccess>]
module Foo3322 =
    let foo: Foo3322 = Foo3322.Foo Foo3321.foo
