namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9067 = Foo of Foo9066 | Bar

[<RequireQualifiedAccess>]
module Foo9067 =
    let foo: Foo9067 = Foo9067.Foo Foo9066.foo
