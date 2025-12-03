namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4201 = Foo of Foo4200 | Bar

[<RequireQualifiedAccess>]
module Foo4201 =
    let foo: Foo4201 = Foo4201.Foo Foo4200.foo
