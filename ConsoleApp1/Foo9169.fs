namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9169 = Foo of Foo9168 | Bar

[<RequireQualifiedAccess>]
module Foo9169 =
    let foo: Foo9169 = Foo9169.Foo Foo9168.foo
