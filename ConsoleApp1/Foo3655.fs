namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3655 = Foo of Foo3654 | Bar

[<RequireQualifiedAccess>]
module Foo3655 =
    let foo: Foo3655 = Foo3655.Foo Foo3654.foo
