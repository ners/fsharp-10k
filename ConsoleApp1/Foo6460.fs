namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6460 = Foo of Foo6459 | Bar

[<RequireQualifiedAccess>]
module Foo6460 =
    let foo: Foo6460 = Foo6460.Foo Foo6459.foo
