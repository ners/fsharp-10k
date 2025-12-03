namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9268 = Foo of Foo9267 | Bar

[<RequireQualifiedAccess>]
module Foo9268 =
    let foo: Foo9268 = Foo9268.Foo Foo9267.foo
