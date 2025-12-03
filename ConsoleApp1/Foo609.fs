namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo609 = Foo of Foo608 | Bar

[<RequireQualifiedAccess>]
module Foo609 =
    let foo: Foo609 = Foo609.Foo Foo608.foo
