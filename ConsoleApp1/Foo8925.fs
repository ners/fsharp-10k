namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8925 = Foo of Foo8924 | Bar

[<RequireQualifiedAccess>]
module Foo8925 =
    let foo: Foo8925 = Foo8925.Foo Foo8924.foo
