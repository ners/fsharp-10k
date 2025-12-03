namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9281 = Foo of Foo9280 | Bar

[<RequireQualifiedAccess>]
module Foo9281 =
    let foo: Foo9281 = Foo9281.Foo Foo9280.foo
