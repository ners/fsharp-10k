namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3331 = Foo of Foo3330 | Bar

[<RequireQualifiedAccess>]
module Foo3331 =
    let foo: Foo3331 = Foo3331.Foo Foo3330.foo
