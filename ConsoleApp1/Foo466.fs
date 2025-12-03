namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo466 = Foo of Foo465 | Bar

[<RequireQualifiedAccess>]
module Foo466 =
    let foo: Foo466 = Foo466.Foo Foo465.foo
