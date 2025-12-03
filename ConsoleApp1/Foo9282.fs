namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9282 = Foo of Foo9281 | Bar

[<RequireQualifiedAccess>]
module Foo9282 =
    let foo: Foo9282 = Foo9282.Foo Foo9281.foo
