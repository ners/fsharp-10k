namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9254 = Foo of Foo9253 | Bar

[<RequireQualifiedAccess>]
module Foo9254 =
    let foo: Foo9254 = Foo9254.Foo Foo9253.foo
