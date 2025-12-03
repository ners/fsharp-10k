namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo418 = Foo of Foo417 | Bar

[<RequireQualifiedAccess>]
module Foo418 =
    let foo: Foo418 = Foo418.Foo Foo417.foo
