namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6067 = Foo of Foo6066 | Bar

[<RequireQualifiedAccess>]
module Foo6067 =
    let foo: Foo6067 = Foo6067.Foo Foo6066.foo
