namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8782 = Foo of Foo8781 | Bar

[<RequireQualifiedAccess>]
module Foo8782 =
    let foo: Foo8782 = Foo8782.Foo Foo8781.foo
