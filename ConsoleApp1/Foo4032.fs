namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4032 = Foo of Foo4031 | Bar

[<RequireQualifiedAccess>]
module Foo4032 =
    let foo: Foo4032 = Foo4032.Foo Foo4031.foo
