namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo788 = Foo of Foo787 | Bar

[<RequireQualifiedAccess>]
module Foo788 =
    let foo: Foo788 = Foo788.Foo Foo787.foo
