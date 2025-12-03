namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9928 = Foo of Foo9927 | Bar

[<RequireQualifiedAccess>]
module Foo9928 =
    let foo: Foo9928 = Foo9928.Foo Foo9927.foo
