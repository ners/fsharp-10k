namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo271 = Foo of Foo270 | Bar

[<RequireQualifiedAccess>]
module Foo271 =
    let foo: Foo271 = Foo271.Foo Foo270.foo
