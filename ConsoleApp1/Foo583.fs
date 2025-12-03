namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo583 = Foo of Foo582 | Bar

[<RequireQualifiedAccess>]
module Foo583 =
    let foo: Foo583 = Foo583.Foo Foo582.foo
