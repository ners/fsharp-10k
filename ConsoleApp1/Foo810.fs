namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo810 = Foo of Foo809 | Bar

[<RequireQualifiedAccess>]
module Foo810 =
    let foo: Foo810 = Foo810.Foo Foo809.foo
