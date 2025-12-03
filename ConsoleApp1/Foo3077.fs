namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3077 = Foo of Foo3076 | Bar

[<RequireQualifiedAccess>]
module Foo3077 =
    let foo: Foo3077 = Foo3077.Foo Foo3076.foo
