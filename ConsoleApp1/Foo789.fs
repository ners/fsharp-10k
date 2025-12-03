namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo789 = Foo of Foo788 | Bar

[<RequireQualifiedAccess>]
module Foo789 =
    let foo: Foo789 = Foo789.Foo Foo788.foo
