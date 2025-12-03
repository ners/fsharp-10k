namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3946 = Foo of Foo3945 | Bar

[<RequireQualifiedAccess>]
module Foo3946 =
    let foo: Foo3946 = Foo3946.Foo Foo3945.foo
