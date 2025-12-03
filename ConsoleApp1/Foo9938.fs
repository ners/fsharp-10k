namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9938 = Foo of Foo9937 | Bar

[<RequireQualifiedAccess>]
module Foo9938 =
    let foo: Foo9938 = Foo9938.Foo Foo9937.foo
