namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo513 = Foo of Foo512 | Bar

[<RequireQualifiedAccess>]
module Foo513 =
    let foo: Foo513 = Foo513.Foo Foo512.foo
