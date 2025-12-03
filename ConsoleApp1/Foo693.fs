namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo693 = Foo of Foo692 | Bar

[<RequireQualifiedAccess>]
module Foo693 =
    let foo: Foo693 = Foo693.Foo Foo692.foo
