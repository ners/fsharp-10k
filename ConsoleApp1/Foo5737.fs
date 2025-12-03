namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5737 = Foo of Foo5736 | Bar

[<RequireQualifiedAccess>]
module Foo5737 =
    let foo: Foo5737 = Foo5737.Foo Foo5736.foo
