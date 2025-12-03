namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo351 = Foo of Foo350 | Bar

[<RequireQualifiedAccess>]
module Foo351 =
    let foo: Foo351 = Foo351.Foo Foo350.foo
