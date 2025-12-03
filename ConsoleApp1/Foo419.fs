namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo419 = Foo of Foo418 | Bar

[<RequireQualifiedAccess>]
module Foo419 =
    let foo: Foo419 = Foo419.Foo Foo418.foo
