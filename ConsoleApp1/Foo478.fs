namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo478 = Foo of Foo477 | Bar

[<RequireQualifiedAccess>]
module Foo478 =
    let foo: Foo478 = Foo478.Foo Foo477.foo
