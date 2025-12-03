namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5693 = Foo of Foo5692 | Bar

[<RequireQualifiedAccess>]
module Foo5693 =
    let foo: Foo5693 = Foo5693.Foo Foo5692.foo
