namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9937 = Foo of Foo9936 | Bar

[<RequireQualifiedAccess>]
module Foo9937 =
    let foo: Foo9937 = Foo9937.Foo Foo9936.foo
