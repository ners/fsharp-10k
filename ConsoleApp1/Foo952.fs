namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo952 = Foo of Foo951 | Bar

[<RequireQualifiedAccess>]
module Foo952 =
    let foo: Foo952 = Foo952.Foo Foo951.foo
