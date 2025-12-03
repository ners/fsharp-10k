namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo350 = Foo of Foo349 | Bar

[<RequireQualifiedAccess>]
module Foo350 =
    let foo: Foo350 = Foo350.Foo Foo349.foo
