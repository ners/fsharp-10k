namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9693 = Foo of Foo9692 | Bar

[<RequireQualifiedAccess>]
module Foo9693 =
    let foo: Foo9693 = Foo9693.Foo Foo9692.foo
