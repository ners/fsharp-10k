namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2782 = Foo of Foo2781 | Bar

[<RequireQualifiedAccess>]
module Foo2782 =
    let foo: Foo2782 = Foo2782.Foo Foo2781.foo
