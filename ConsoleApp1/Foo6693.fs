namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6693 = Foo of Foo6692 | Bar

[<RequireQualifiedAccess>]
module Foo6693 =
    let foo: Foo6693 = Foo6693.Foo Foo6692.foo
