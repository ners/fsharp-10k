namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo38 = Foo of Foo37 | Bar

[<RequireQualifiedAccess>]
module Foo38 =
    let foo: Foo38 = Foo38.Foo Foo37.foo
