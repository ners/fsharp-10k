namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4683 = Foo of Foo4682 | Bar

[<RequireQualifiedAccess>]
module Foo4683 =
    let foo: Foo4683 = Foo4683.Foo Foo4682.foo
