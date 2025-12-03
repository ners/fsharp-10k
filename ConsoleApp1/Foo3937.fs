namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3937 = Foo of Foo3936 | Bar

[<RequireQualifiedAccess>]
module Foo3937 =
    let foo: Foo3937 = Foo3937.Foo Foo3936.foo
