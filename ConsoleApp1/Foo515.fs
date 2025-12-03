namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo515 = Foo of Foo514 | Bar

[<RequireQualifiedAccess>]
module Foo515 =
    let foo: Foo515 = Foo515.Foo Foo514.foo
