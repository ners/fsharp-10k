namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3104 = Foo of Foo3103 | Bar

[<RequireQualifiedAccess>]
module Foo3104 =
    let foo: Foo3104 = Foo3104.Foo Foo3103.foo
