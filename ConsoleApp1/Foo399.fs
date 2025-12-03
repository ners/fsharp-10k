namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo399 = Foo of Foo398 | Bar

[<RequireQualifiedAccess>]
module Foo399 =
    let foo: Foo399 = Foo399.Foo Foo398.foo
